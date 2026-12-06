using DevPortfolio.Web.Data;
using DevPortfolio.Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DevPortfolio.Tests.Integration;

public class PortfolioWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"DevPortfolioIntegration_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Server=.;Database=IntegrationTestPlaceholder;");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll(typeof(DbContextOptions<ApplicationDbContext>));
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureCreated();

            PortfolioDataSeeder.SeedAsync(db).GetAwaiter().GetResult();

            if (!db.Projects.Any(p => p.Slug == "secret-draft"))
            {
                db.Projects.Add(new Project
                {
                    Title = "Secret Draft Project",
                    Slug = "secret-draft",
                    Summary = "Unpublished draft",
                    Description = "Must not be publicly visible.",
                    Status = ProjectStatus.Draft
                });
            }

            if (!db.Experiences.Any())
            {
                db.Experiences.Add(new Experience
                {
                    Company = "Test Engineering Co.",
                    Position = "C# Developer",
                    Description = "Developed ASP.NET Core web applications.",
                    StartDate = new DateOnly(2024, 1, 1),
                    IsCurrent = true
                });
            }

            if (!db.Educations.Any())
            {
                db.Educations.Add(new Education
                {
                    Institution = "Integration Test University",
                    Degree = "B.Sc.",
                    FieldOfStudy = "Computer Science",
                    StartDate = new DateOnly(2020, 6, 1),
                    EndDate = new DateOnly(2024, 3, 1),
                    IsCurrent = false
                });
            }

            db.SaveChanges();
        });
    }
}
