using System.Net;
using System.Text.RegularExpressions;
using DevPortfolio.Web.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DevPortfolio.Tests.Integration;

public partial class PublicAndSecurityIntegrationTests : IClassFixture<PortfolioWebApplicationFactory>
{
    private readonly PortfolioWebApplicationFactory _factory;

    [GeneratedRegex(@"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""", RegexOptions.Compiled)]
    private static partial Regex AntiForgeryTokenRegex();

    public PublicAndSecurityIntegrationTests(PortfolioWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/Projects")]
    [InlineData("/Projects/devportfolio")]
    [InlineData("/Projects/sportcomplex")]
    [InlineData("/Projects/factory-monitoring-dashboard")]
    [InlineData("/Experience")]
    [InlineData("/About")]
    [InlineData("/Contact")]
    [InlineData("/Admin/Account/Login")]
    public async Task PublicRoutes_ReturnOkWithSecurityHeaders(string path)
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
        Assert.Equal("strict-origin-when-cross-origin", response.Headers.GetValues("Referrer-Policy").Single());
        Assert.Contains("script-src 'self'", response.Headers.GetValues("Content-Security-Policy").Single());
    }

    [Fact]
    public async Task ProjectsFilter_ByTechnology_ReturnsMatchingPublishedProjectOnly()
    {
        using var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/Projects?technology=MySQL");

        Assert.Contains("SportComplex", html);
        Assert.DoesNotContain("Factory Monitoring Dashboard", html);
        Assert.DoesNotContain("Secret Draft Project", html);
    }

    [Theory]
    [InlineData("/Projects/secret-draft")]
    [InlineData("/does-not-exist-xyz")]
    public async Task DraftProjectAndUnknownRoute_ReturnCustom404WithoutStackTrace(string path)
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync(path);
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Page not found", body);
        Assert.DoesNotContain("StackTrace", body, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("/Admin")]
    [InlineData("/Admin/Dashboard")]
    [InlineData("/Admin/Projects")]
    [InlineData("/Admin/Projects/Create")]
    [InlineData("/Admin/Technologies")]
    [InlineData("/Admin/Experiences")]
    [InlineData("/Admin/Educations")]
    [InlineData("/Admin/Messages")]
    public async Task AnonymousRequestToAdminRoutes_RedirectsToAdminLogin(string adminPath)
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await client.GetAsync(adminPath);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.StartsWith("/Admin/Account/Login", response.Headers.Location.PathAndQuery, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ContactPost_WithoutAntiForgeryToken_ReturnsBadRequest()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Name"] = "Test User",
            ["Email"] = "test@example.com",
            ["Subject"] = "CSRF check",
            ["Message"] = "This submission omits the anti-forgery token."
        });

        var response = await client.PostAsync("/Contact", form);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ContactPost_WithValidAntiForgeryToken_SavesMessageAndRedirects()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var getResponse = await client.GetAsync("/Contact");
        getResponse.EnsureSuccessStatusCode();
        var html = await getResponse.Content.ReadAsStringAsync();

        var match = AntiForgeryTokenRegex().Match(html);
        Assert.True(match.Success, "Could not locate __RequestVerificationToken in /Contact form.");

        var token = match.Groups[1].Value;
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Name"] = "Hiring Manager",
            ["Email"] = "hiring@company.example",
            ["Subject"] = "C# Developer Interview",
            ["Message"] = "Hello, we reviewed your DevPortfolio project and would like to schedule an interview."
        });

        var postResponse = await client.PostAsync("/Contact", form);

        Assert.Equal(HttpStatusCode.Redirect, postResponse.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var saved = await db.ContactMessages.FirstOrDefaultAsync(m => m.Email == "hiring@company.example");
        Assert.NotNull(saved);
        Assert.Equal("C# Developer Interview", saved.Subject);
        Assert.False(saved.IsRead);
    }

    [Fact]
    public async Task HomePage_WithThaiCultureQuery_RendersThaiLanguageContent()
    {
        using var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/?culture=th");

        Assert.Contains("<html lang=\"th\">", html);
        Assert.Contains("ดูผลงานทั้งหมด", html);
        Assert.Contains("หน้าแรก", html);
    }

    [Fact]
    public async Task LanguageSwitchPost_SetsCultureCookie_AndPreventsOpenRedirect()
    {
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var homeHtml = await client.GetStringAsync("/");
        var match = AntiForgeryTokenRegex().Match(homeHtml);
        Assert.True(match.Success);

        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = match.Groups[1].Value,
            ["culture"] = "th",
            ["returnUrl"] = "https://malicious.example/phish"
        });

        var response = await client.PostAsync("/Language/Set", form);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/", response.Headers.Location?.OriginalString);
        Assert.Contains(
            response.Headers.GetValues("Set-Cookie"),
            c => c.Contains(".AspNetCore.Culture=", StringComparison.Ordinal) && c.Contains("th", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsOkHealthy()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", body);
    }

    [Theory]
    [InlineData("/Experience")]
    [InlineData("/About")]
    public async Task ExperienceAndAboutPages_RenderDatabaseEducationHistory(string path)
    {
        using var client = _factory.CreateClient();

        var html = await client.GetStringAsync(path);

        Assert.Contains("Integration Test University", html);
        Assert.Contains("Computer Science", html);
    }
}
