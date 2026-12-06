using DevPortfolio.Web.Areas.Admin.ViewModels;
using DevPortfolio.Web.Data;
using DevPortfolio.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Web.Services;

public class AdminProjectService : IAdminProjectService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IImageStorageService _imageStorage;

    public AdminProjectService(ApplicationDbContext dbContext, IImageStorageService imageStorage)
    {
        _dbContext = dbContext;
        _imageStorage = imageStorage;
    }

    public async Task<AdminDashboardViewModel> GetDashboardSummaryAsync(CancellationToken cancellationToken = default)
    {
        var totalProjects = await _dbContext.Projects.CountAsync(cancellationToken);
        var publishedProjects = await _dbContext.Projects.CountAsync(p => p.Status == ProjectStatus.Published, cancellationToken);
        var totalTechnologies = await _dbContext.Technologies.CountAsync(cancellationToken);
        var totalExperiences = await _dbContext.Experiences.CountAsync(cancellationToken);
        var totalEducations = await _dbContext.Educations.CountAsync(cancellationToken);
        var totalMessages = await _dbContext.ContactMessages.CountAsync(cancellationToken);
        var unreadMessages = await _dbContext.ContactMessages.CountAsync(m => !m.IsRead, cancellationToken);

        return new AdminDashboardViewModel
        {
            TotalProjects = totalProjects,
            PublishedProjects = publishedProjects,
            DraftProjects = totalProjects - publishedProjects,
            TotalTechnologies = totalTechnologies,
            TotalExperiences = totalExperiences,
            TotalEducations = totalEducations,
            TotalMessages = totalMessages,
            UnreadMessages = unreadMessages
        };
    }

    public async Task<IReadOnlyList<AdminProjectListItemViewModel>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Projects
            .AsNoTracking()
            .OrderBy(p => p.SortOrder)
            .ThenByDescending(p => p.UpdatedAtUtc)
            .Select(p => new AdminProjectListItemViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                Status = p.Status,
                IsFeatured = p.IsFeatured,
                SortOrder = p.SortOrder,
                TechnologyCount = p.ProjectTechnologies.Count,
                ImageCount = p.Images.Count,
                UpdatedAtUtc = p.UpdatedAtUtc
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectFormViewModel> BuildEmptyProjectFormAsync(CancellationToken cancellationToken = default)
    {
        var model = new ProjectFormViewModel();
        await PopulateProjectFormLookupsAsync(model, cancellationToken);
        return model;
    }

    public async Task<ProjectFormViewModel?> GetProjectForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await _dbContext.Projects
            .AsNoTracking()
            .Include(p => p.ProjectTechnologies)
            .Include(p => p.Images.OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (project is null)
        {
            return null;
        }

        var model = new ProjectFormViewModel
        {
            Id = project.Id,
            Title = project.Title,
            Slug = project.Slug,
            Summary = project.Summary,
            Description = project.Description,
            ProblemStatement = project.ProblemStatement,
            Solution = project.Solution,
            Responsibilities = project.Responsibilities,
            Architecture = project.Architecture,
            DatabaseDesign = project.DatabaseDesign,
            ChallengesAndLessons = project.ChallengesAndLessons,
            GitHubUrl = project.GitHubUrl,
            DemoUrl = project.DemoUrl,
            Status = project.Status,
            IsFeatured = project.IsFeatured,
            SortOrder = project.SortOrder,
            SelectedTechnologyIds = project.ProjectTechnologies.Select(pt => pt.TechnologyId).ToList(),
            Images = project.Images
                .OrderBy(i => i.SortOrder)
                .Select(i => new AdminProjectImageViewModel
                {
                    Id = i.Id,
                    ProjectId = i.ProjectId,
                    ImageUrl = i.ImageUrl,
                    AltText = i.AltText,
                    SortOrder = i.SortOrder
                })
                .ToList()
        };

        await PopulateProjectFormLookupsAsync(model, cancellationToken);
        return model;
    }

    public async Task PopulateProjectFormLookupsAsync(ProjectFormViewModel model, CancellationToken cancellationToken = default)
    {
        var selectedSet = new HashSet<int>(model.SelectedTechnologyIds ?? new List<int>());
        var technologies = await _dbContext.Technologies
            .AsNoTracking()
            .OrderBy(t => t.Category)
            .ThenBy(t => t.Name)
            .ToListAsync(cancellationToken);

        model.AvailableTechnologies = technologies
            .Select(t => new TechnologyCheckboxViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Category = t.Category,
                Selected = selectedSet.Contains(t.Id)
            })
            .ToList();

        if (model.Id.HasValue)
        {
            model.Images = await _dbContext.ProjectImages
                .AsNoTracking()
                .Where(i => i.ProjectId == model.Id.Value)
                .OrderBy(i => i.SortOrder)
                .Select(i => new AdminProjectImageViewModel
                {
                    Id = i.Id,
                    ProjectId = i.ProjectId,
                    ImageUrl = i.ImageUrl,
                    AltText = i.AltText,
                    SortOrder = i.SortOrder
                })
                .ToListAsync(cancellationToken);
        }
    }

    public async Task<AdminOperationResult> CreateProjectAsync(ProjectFormViewModel model, CancellationToken cancellationToken = default)
    {
        var slug = SlugHelper.Normalize(string.IsNullOrWhiteSpace(model.Slug) ? model.Title : model.Slug);
        if (string.IsNullOrWhiteSpace(slug))
        {
            return new AdminOperationResult(false, "Could not generate a valid URL slug. Please enter alphanumeric characters in Title or Slug.");
        }

        if (slug.Length > 160)
        {
            return new AdminOperationResult(false, "Slug cannot exceed 160 characters.");
        }

        var slugExists = await _dbContext.Projects
            .AnyAsync(p => p.Slug == slug, cancellationToken);
        if (slugExists)
        {
            return new AdminOperationResult(false, $"A project with slug '{slug}' already exists.");
        }

        var validTechIds = await ResolveValidTechnologyIdsAsync(model.SelectedTechnologyIds, cancellationToken);
        var nowUtc = DateTime.UtcNow;

        var project = new Project
        {
            Title = model.Title.Trim(),
            Slug = slug,
            Summary = model.Summary.Trim(),
            Description = model.Description.Trim(),
            ProblemStatement = NormalizeOptional(model.ProblemStatement),
            Solution = NormalizeOptional(model.Solution),
            Responsibilities = NormalizeOptional(model.Responsibilities),
            Architecture = NormalizeOptional(model.Architecture),
            DatabaseDesign = NormalizeOptional(model.DatabaseDesign),
            ChallengesAndLessons = NormalizeOptional(model.ChallengesAndLessons),
            GitHubUrl = NormalizeOptional(model.GitHubUrl),
            DemoUrl = NormalizeOptional(model.DemoUrl),
            Status = model.Status,
            IsFeatured = model.IsFeatured,
            SortOrder = model.SortOrder,
            CreatedAtUtc = nowUtc,
            UpdatedAtUtc = nowUtc
        };

        foreach (var techId in validTechIds)
        {
            project.ProjectTechnologies.Add(new ProjectTechnology
            {
                Project = project,
                TechnologyId = techId
            });
        }

        _dbContext.Projects.Add(project);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AdminOperationResult(true, EntityId: project.Id);
    }

    public async Task<AdminOperationResult> UpdateProjectAsync(int id, ProjectFormViewModel model, CancellationToken cancellationToken = default)
    {
        var project = await _dbContext.Projects
            .Include(p => p.ProjectTechnologies)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (project is null)
        {
            return new AdminOperationResult(false, "Project was not found.");
        }

        var slug = SlugHelper.Normalize(string.IsNullOrWhiteSpace(model.Slug) ? model.Title : model.Slug);
        if (string.IsNullOrWhiteSpace(slug))
        {
            return new AdminOperationResult(false, "Could not generate a valid URL slug. Please enter alphanumeric characters in Title or Slug.");
        }

        if (slug.Length > 160)
        {
            return new AdminOperationResult(false, "Slug cannot exceed 160 characters.");
        }

        var duplicateSlug = await _dbContext.Projects
            .AnyAsync(p => p.Slug == slug && p.Id != id, cancellationToken);
        if (duplicateSlug)
        {
            return new AdminOperationResult(false, $"Another project already uses slug '{slug}'.");
        }

        project.Title = model.Title.Trim();
        project.Slug = slug;
        project.Summary = model.Summary.Trim();
        project.Description = model.Description.Trim();
        project.ProblemStatement = NormalizeOptional(model.ProblemStatement);
        project.Solution = NormalizeOptional(model.Solution);
        project.Responsibilities = NormalizeOptional(model.Responsibilities);
        project.Architecture = NormalizeOptional(model.Architecture);
        project.DatabaseDesign = NormalizeOptional(model.DatabaseDesign);
        project.ChallengesAndLessons = NormalizeOptional(model.ChallengesAndLessons);
        project.GitHubUrl = NormalizeOptional(model.GitHubUrl);
        project.DemoUrl = NormalizeOptional(model.DemoUrl);
        project.Status = model.Status;
        project.IsFeatured = model.IsFeatured;
        project.SortOrder = model.SortOrder;
        project.UpdatedAtUtc = DateTime.UtcNow;

        var validTechIds = await ResolveValidTechnologyIdsAsync(model.SelectedTechnologyIds, cancellationToken);
        var desiredSet = new HashSet<int>(validTechIds);

        var toRemove = project.ProjectTechnologies
            .Where(pt => !desiredSet.Contains(pt.TechnologyId))
            .ToList();
        foreach (var item in toRemove)
        {
            project.ProjectTechnologies.Remove(item);
        }

        var existingSet = new HashSet<int>(project.ProjectTechnologies.Select(pt => pt.TechnologyId));
        foreach (var techId in desiredSet)
        {
            if (!existingSet.Contains(techId))
            {
                project.ProjectTechnologies.Add(new ProjectTechnology
                {
                    ProjectId = project.Id,
                    TechnologyId = techId
                });
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true, EntityId: project.Id);
    }

    public async Task<AdminOperationResult> ToggleProjectStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (project is null)
        {
            return new AdminOperationResult(false, "Project was not found.");
        }

        project.Status = project.Status == ProjectStatus.Published
            ? ProjectStatus.Draft
            : ProjectStatus.Published;
        project.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true, EntityId: project.Id);
    }

    public async Task<AdminOperationResult> DeleteProjectAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await _dbContext.Projects
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (project is null)
        {
            return new AdminOperationResult(false, "Project was not found.");
        }

        var imageUrls = project.Images.Select(i => i.ImageUrl).ToList();

        _dbContext.Projects.Remove(project);
        await _dbContext.SaveChangesAsync(cancellationToken);

        foreach (var imageUrl in imageUrls)
        {
            _imageStorage.DeleteProjectImage(imageUrl);
        }

        return new AdminOperationResult(true);
    }

    public async Task<AdminOperationResult> AddProjectImageAsync(
        int projectId,
        IFormFile file,
        string altText,
        int sortOrder,
        CancellationToken cancellationToken = default)
    {
        var project = await _dbContext.Projects.FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
        if (project is null)
        {
            return new AdminOperationResult(false, "Project was not found.");
        }

        if (string.IsNullOrWhiteSpace(altText))
        {
            return new AdminOperationResult(false, "Alt text is required for uploaded images.");
        }

        var saveResult = await _imageStorage.SaveProjectImageAsync(file, cancellationToken);
        if (!saveResult.Succeeded || string.IsNullOrWhiteSpace(saveResult.RelativeUrl))
        {
            return new AdminOperationResult(false, saveResult.ErrorMessage ?? "Image upload failed.");
        }

        var image = new ProjectImage
        {
            ProjectId = projectId,
            ImageUrl = saveResult.RelativeUrl,
            AltText = altText.Trim(),
            SortOrder = sortOrder
        };

        _dbContext.ProjectImages.Add(image);
        project.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AdminOperationResult(true, EntityId: image.Id);
    }

    public async Task<AdminOperationResult> DeleteProjectImageAsync(int imageId, CancellationToken cancellationToken = default)
    {
        var image = await _dbContext.ProjectImages.FirstOrDefaultAsync(i => i.Id == imageId, cancellationToken);
        if (image is null)
        {
            return new AdminOperationResult(false, "Image was not found.");
        }

        var projectId = image.ProjectId;
        var imageUrl = image.ImageUrl;

        _dbContext.ProjectImages.Remove(image);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _imageStorage.DeleteProjectImage(imageUrl);

        return new AdminOperationResult(true, EntityId: projectId);
    }

    public async Task<IReadOnlyList<AdminTechnologyListItemViewModel>> GetTechnologiesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Technologies
            .AsNoTracking()
            .OrderBy(t => t.Category)
            .ThenBy(t => t.Name)
            .Select(t => new AdminTechnologyListItemViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Category = t.Category,
                ProjectCount = t.ProjectTechnologies.Count
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<TechnologyFormViewModel?> GetTechnologyForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        var tech = await _dbContext.Technologies
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (tech is null)
        {
            return null;
        }

        return new TechnologyFormViewModel
        {
            Id = tech.Id,
            Name = tech.Name,
            Category = tech.Category
        };
    }

    public async Task<AdminOperationResult> CreateTechnologyAsync(TechnologyFormViewModel model, CancellationToken cancellationToken = default)
    {
        var name = model.Name.Trim();
        var category = model.Category.Trim();

        var exists = await _dbContext.Technologies
            .AnyAsync(t => t.Name.ToLower() == name.ToLower(), cancellationToken);
        if (exists)
        {
            return new AdminOperationResult(false, $"Technology '{name}' already exists.");
        }

        var entity = new Technology
        {
            Name = name,
            Category = category
        };

        _dbContext.Technologies.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true, EntityId: entity.Id);
    }

    public async Task<AdminOperationResult> UpdateTechnologyAsync(int id, TechnologyFormViewModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Technologies.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (entity is null)
        {
            return new AdminOperationResult(false, "Technology was not found.");
        }

        var name = model.Name.Trim();
        var duplicate = await _dbContext.Technologies
            .AnyAsync(t => t.Id != id && t.Name.ToLower() == name.ToLower(), cancellationToken);
        if (duplicate)
        {
            return new AdminOperationResult(false, $"Another technology named '{name}' already exists.");
        }

        entity.Name = name;
        entity.Category = model.Category.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true, EntityId: entity.Id);
    }

    public async Task<AdminOperationResult> DeleteTechnologyAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Technologies.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (entity is null)
        {
            return new AdminOperationResult(false, "Technology was not found.");
        }

        _dbContext.Technologies.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true);
    }

    private async Task<List<int>> ResolveValidTechnologyIdsAsync(
        IEnumerable<int>? requestedIds,
        CancellationToken cancellationToken)
    {
        var ids = requestedIds?.Distinct().ToList() ?? new List<int>();
        if (ids.Count == 0)
        {
            return new List<int>();
        }

        return await _dbContext.Technologies
            .Where(t => ids.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync(cancellationToken);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
