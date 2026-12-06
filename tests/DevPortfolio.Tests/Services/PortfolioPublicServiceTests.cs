using DevPortfolio.Web.Data;
using DevPortfolio.Web.Models;
using DevPortfolio.Web.Services;
using DevPortfolio.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Tests.Services;

public class PortfolioPublicServiceTests
{
    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"DevPortfolioTests_{Guid.NewGuid():N}")
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task SeedAsync_IsIdempotent_AndSeedsThreePublishedProjects()
    {
        await using var context = CreateInMemoryContext();

        await PortfolioDataSeeder.SeedAsync(context);
        await PortfolioDataSeeder.SeedAsync(context);

        var projects = await context.Projects.ToListAsync();
        Assert.Equal(3, projects.Count);
        Assert.All(projects, p => Assert.Equal(ProjectStatus.Published, p.Status));
        Assert.Contains(projects, p => p.Slug == "sportcomplex");
        Assert.Contains(projects, p => p.Slug == "factory-monitoring-dashboard");
        Assert.Contains(projects, p => p.Slug == "devportfolio");
    }

    [Fact]
    public async Task GetPublishedProjectsAsync_ExcludesDraftProjects_AndFiltersBySearchAndTechnology()
    {
        await using var context = CreateInMemoryContext();
        await PortfolioDataSeeder.SeedAsync(context);

        context.Projects.Add(new Project
        {
            Title = "Internal Draft Prototype",
            Slug = "internal-draft-prototype",
            Summary = "Unpublished draft project",
            Description = "Should never be returned publicly.",
            Status = ProjectStatus.Draft
        });
        await context.SaveChangesAsync();

        var service = new PortfolioPublicService(context);

        var allPublished = await service.GetPublishedProjectsAsync();
        Assert.Equal(3, allPublished.Projects.Count);
        Assert.DoesNotContain(allPublished.Projects, p => p.Slug == "internal-draft-prototype");

        var mysqlFiltered = await service.GetPublishedProjectsAsync(technology: "MySQL");
        var onlySportComplex = Assert.Single(mysqlFiltered.Projects);
        Assert.Equal("sportcomplex", onlySportComplex.Slug);

        var searchFiltered = await service.GetPublishedProjectsAsync(search: "Node-RED");
        var onlyFactory = Assert.Single(searchFiltered.Projects);
        Assert.Equal("factory-monitoring-dashboard", onlyFactory.Slug);
    }

    [Fact]
    public async Task GetPublishedProjectBySlugAsync_ReturnsNullForDraftAndOrderedDetailsForPublished()
    {
        await using var context = CreateInMemoryContext();
        await PortfolioDataSeeder.SeedAsync(context);

        var published = await context.Projects.SingleAsync(p => p.Slug == "devportfolio");
        published.Images.Add(new ProjectImage { ImageUrl = "/images/second.png", AltText = "Second", SortOrder = 2 });
        published.Images.Add(new ProjectImage { ImageUrl = "/images/first.png", AltText = "First", SortOrder = 1 });

        context.Projects.Add(new Project
        {
            Title = "Hidden Draft",
            Slug = "hidden-draft",
            Summary = "Hidden",
            Description = "Hidden",
            Status = ProjectStatus.Draft
        });
        await context.SaveChangesAsync();

        var service = new PortfolioPublicService(context);

        Assert.Null(await service.GetPublishedProjectBySlugAsync("hidden-draft"));
        Assert.Null(await service.GetPublishedProjectBySlugAsync("does-not-exist"));

        var detail = await service.GetPublishedProjectBySlugAsync("devportfolio");
        Assert.NotNull(detail);
        Assert.Equal("DevPortfolio", detail.Title);
        Assert.NotEmpty(detail.TechnologyGroups);
        Assert.Equal(new[] { "First", "Second" }, detail.Screenshots.Select(s => s.AltText).ToArray());
    }

    [Fact]
    public async Task ContactService_SubmitMessageAsync_TrimsAndSavesUnreadUtcMessage()
    {
        await using var context = CreateInMemoryContext();
        var service = new ContactService(context);

        var id = await service.SubmitMessageAsync(new ContactFormViewModel
        {
            Name = "  Alex Hiring  ",
            Email = "  alex@example.com ",
            Subject = "  Interview  ",
            Message = "  We reviewed your ASP.NET Core portfolio.  "
        });

        var saved = await context.ContactMessages.SingleAsync(m => m.Id == id);
        Assert.Equal("Alex Hiring", saved.Name);
        Assert.Equal("alex@example.com", saved.Email);
        Assert.Equal("Interview", saved.Subject);
        Assert.Equal("We reviewed your ASP.NET Core portfolio.", saved.Message);
        Assert.False(saved.IsRead);
        Assert.Equal(DateTimeKind.Utc, saved.CreatedAtUtc.Kind);
    }
}
