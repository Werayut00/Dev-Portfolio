using DevPortfolio.Web.Areas.Admin.ViewModels;
using DevPortfolio.Web.Data;
using DevPortfolio.Web.Models;
using DevPortfolio.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Tests.Services;

public class AdminProjectServiceTests
{
    private sealed class FakeImageStorageService : IImageStorageService
    {
        public List<string> DeletedUrls { get; } = new();

        public Task<ImageSaveResult> SaveProjectImageAsync(IFormFile file, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ImageSaveResult(true, "/images/projects/fake.png", null));

        public void DeleteProjectImage(string? relativeUrl)
        {
            if (!string.IsNullOrWhiteSpace(relativeUrl))
            {
                DeletedUrls.Add(relativeUrl);
            }
        }
    }

    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"AdminTests_{Guid.NewGuid():N}")
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task CreateProjectAsync_GeneratesSlugAssignsTechnologiesAndBlocksDuplicates()
    {
        await using var context = CreateInMemoryContext();
        var csharp = new Technology { Name = "C#", Category = "Backend" };
        var sql = new Technology { Name = "SQL Server", Category = "Database" };
        context.Technologies.AddRange(csharp, sql);
        await context.SaveChangesAsync();

        var service = new AdminProjectService(context, new FakeImageStorageService());

        var createResult = await service.CreateProjectAsync(new ProjectFormViewModel
        {
            Title = "Order Tracking API!",
            Summary = "Tracks warehouse orders.",
            Description = "Detailed architecture overview.",
            Status = ProjectStatus.Draft,
            SelectedTechnologyIds = new List<int> { csharp.Id, sql.Id }
        });

        Assert.True(createResult.Succeeded);
        Assert.NotNull(createResult.EntityId);

        var created = await context.Projects
            .Include(p => p.ProjectTechnologies)
            .SingleAsync(p => p.Id == createResult.EntityId.Value);

        Assert.Equal("order-tracking-api", created.Slug);
        Assert.Equal(2, created.ProjectTechnologies.Count);

        var duplicateResult = await service.CreateProjectAsync(new ProjectFormViewModel
        {
            Title = "Order Tracking API",
            Slug = "order-tracking-api",
            Summary = "Duplicate slug test.",
            Description = "Should fail."
        });

        Assert.False(duplicateResult.Succeeded);
        Assert.Contains("already exists", duplicateResult.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UpdateToggleAndDeleteProject_WorkAndCleanUpImages()
    {
        await using var context = CreateInMemoryContext();
        var tech1 = new Technology { Name = "C#", Category = "Backend" };
        var tech2 = new Technology { Name = "EF Core", Category = "Data" };
        context.Technologies.AddRange(tech1, tech2);
        await context.SaveChangesAsync();

        var fakeStorage = new FakeImageStorageService();
        var service = new AdminProjectService(context, fakeStorage);

        var created = await service.CreateProjectAsync(new ProjectFormViewModel
        {
            Title = "Inventory Portal",
            Summary = "Initial summary",
            Description = "Initial description",
            Status = ProjectStatus.Draft,
            SelectedTechnologyIds = new List<int> { tech1.Id }
        });

        var projectId = created.EntityId!.Value;
        context.ProjectImages.Add(new ProjectImage
        {
            ProjectId = projectId,
            ImageUrl = "/images/projects/sample.png",
            AltText = "Sample",
            SortOrder = 1
        });
        await context.SaveChangesAsync();

        var updateResult = await service.UpdateProjectAsync(projectId, new ProjectFormViewModel
        {
            Title = "Inventory Portal v2",
            Slug = "inventory-portal-v2",
            Summary = "Updated summary",
            Description = "Updated description",
            Status = ProjectStatus.Draft,
            SelectedTechnologyIds = new List<int> { tech2.Id }
        });
        Assert.True(updateResult.Succeeded);

        var toggleResult = await service.ToggleProjectStatusAsync(projectId);
        Assert.True(toggleResult.Succeeded);

        var updated = await context.Projects
            .Include(p => p.ProjectTechnologies)
            .SingleAsync(p => p.Id == projectId);
        Assert.Equal(ProjectStatus.Published, updated.Status);
        Assert.Equal(new[] { tech2.Id }, updated.ProjectTechnologies.Select(pt => pt.TechnologyId).ToArray());

        var deleteResult = await service.DeleteProjectAsync(projectId);
        Assert.True(deleteResult.Succeeded);
        Assert.False(await context.Projects.AnyAsync(p => p.Id == projectId));
        Assert.Contains("/images/projects/sample.png", fakeStorage.DeletedUrls);
    }

    [Fact]
    public async Task TechnologyCrud_PreventsDuplicateNamesCaseInsensitively()
    {
        await using var context = CreateInMemoryContext();
        var service = new AdminProjectService(context, new FakeImageStorageService());

        var first = await service.CreateTechnologyAsync(new TechnologyFormViewModel
        {
            Name = "SQL Server",
            Category = "Database"
        });
        Assert.True(first.Succeeded);

        var duplicate = await service.CreateTechnologyAsync(new TechnologyFormViewModel
        {
            Name = "sql server",
            Category = "Database"
        });
        Assert.False(duplicate.Succeeded);

        var update = await service.UpdateTechnologyAsync(first.EntityId!.Value, new TechnologyFormViewModel
        {
            Name = "Microsoft SQL Server",
            Category = "Database"
        });
        Assert.True(update.Succeeded);

        var delete = await service.DeleteTechnologyAsync(first.EntityId.Value);
        Assert.True(delete.Succeeded);
        Assert.Empty(await context.Technologies.ToListAsync());
    }
}
