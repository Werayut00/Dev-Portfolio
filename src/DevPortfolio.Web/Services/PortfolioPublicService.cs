using DevPortfolio.Web.Data;
using DevPortfolio.Web.Models;
using DevPortfolio.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Web.Services;

public class PortfolioPublicService : IPortfolioPublicService
{
    private static readonly IReadOnlyList<TechnologyGroupViewModel> CoreStackFallback = new[]
    {
        new TechnologyGroupViewModel
        {
            Category = "Backend & Framework",
            Items = new[] { "C#", "ASP.NET Core MVC", "Entity Framework Core", "ASP.NET Core Identity" }
        },
        new TechnologyGroupViewModel
        {
            Category = "Database & Data Access",
            Items = new[] { "Microsoft SQL Server", "EF Core Migrations", "LINQ", "Relational Modeling" }
        },
        new TechnologyGroupViewModel
        {
            Category = "Frontend & Tooling",
            Items = new[] { "Razor Views", "Bootstrap 5", "HTML5 / CSS3", "Vanilla JavaScript", "xUnit", "Git" }
        }
    };

    private readonly ApplicationDbContext _dbContext;

    public PortfolioPublicService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<HomeViewModel> GetHomePageDataAsync(CancellationToken cancellationToken = default)
    {
        var featuredProjects = await _dbContext.Projects
            .AsNoTracking()
            .Where(p => p.Status == ProjectStatus.Published)
            .OrderByDescending(p => p.IsFeatured)
            .ThenBy(p => p.SortOrder)
            .ThenByDescending(p => p.UpdatedAtUtc)
            .Take(3)
            .Select(p => new ProjectCardViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                Summary = p.Summary,
                IsFeatured = p.IsFeatured,
                GitHubUrl = p.GitHubUrl,
                DemoUrl = p.DemoUrl,
                Technologies = p.ProjectTechnologies
                    .OrderBy(pt => pt.Technology.Name)
                    .Select(pt => pt.Technology.Name)
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        var recentExperiences = await _dbContext.Experiences
            .AsNoTracking()
            .OrderByDescending(e => e.IsCurrent)
            .ThenByDescending(e => e.StartDate)
            .ThenBy(e => e.SortOrder)
            .Take(3)
            .Select(e => new ExperienceItemViewModel
            {
                Id = e.Id,
                Company = e.Company,
                Position = e.Position,
                Description = e.Description,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                IsCurrent = e.IsCurrent
            })
            .ToListAsync(cancellationToken);

        var dbTechnologies = await _dbContext.Technologies
            .AsNoTracking()
            .OrderBy(t => t.Category)
            .ThenBy(t => t.Name)
            .ToListAsync(cancellationToken);

        IReadOnlyList<TechnologyGroupViewModel> primaryTechnologies = dbTechnologies.Count > 0
            ? dbTechnologies
                .GroupBy(t => t.Category)
                .Select(g => new TechnologyGroupViewModel
                {
                    Category = g.Key,
                    Items = g.Select(t => t.Name).ToList()
                })
                .ToList()
            : CoreStackFallback;

        return new HomeViewModel
        {
            FeaturedProjects = featuredProjects,
            RecentExperiences = recentExperiences,
            PrimaryTechnologies = primaryTechnologies
        };
    }

    public async Task<IReadOnlyList<ExperienceItemViewModel>> GetExperiencesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Experiences
            .AsNoTracking()
            .OrderByDescending(e => e.IsCurrent)
            .ThenByDescending(e => e.StartDate)
            .ThenBy(e => e.SortOrder)
            .Select(e => new ExperienceItemViewModel
            {
                Id = e.Id,
                Company = e.Company,
                Position = e.Position,
                Description = e.Description,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                IsCurrent = e.IsCurrent
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EducationItemViewModel>> GetEducationsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Educations
            .AsNoTracking()
            .OrderByDescending(e => e.IsCurrent)
            .ThenByDescending(e => e.StartDate)
            .ThenBy(e => e.SortOrder)
            .Select(e => new EducationItemViewModel
            {
                Id = e.Id,
                Institution = e.Institution,
                Degree = e.Degree,
                FieldOfStudy = e.FieldOfStudy,
                Gpa = e.Gpa,
                Description = e.Description,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                IsCurrent = e.IsCurrent
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectListViewModel> GetPublishedProjectsAsync(
        string? search = null,
        string? technology = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var normalizedTech = string.IsNullOrWhiteSpace(technology) ? null : technology.Trim();

        var availableTechnologies = await _dbContext.ProjectTechnologies
            .AsNoTracking()
            .Where(pt => pt.Project.Status == ProjectStatus.Published)
            .Select(pt => pt.Technology.Name)
            .Distinct()
            .OrderBy(name => name)
            .ToListAsync(cancellationToken);

        var query = _dbContext.Projects
            .AsNoTracking()
            .Where(p => p.Status == ProjectStatus.Published);

        if (normalizedTech is not null)
        {
            var techLower = normalizedTech.ToLower();
            query = query.Where(p =>
                p.ProjectTechnologies.Any(pt => pt.Technology.Name.ToLower() == techLower));
        }

        if (normalizedSearch is not null)
        {
            var searchLower = normalizedSearch.ToLower();
            query = query.Where(p =>
                p.Title.ToLower().Contains(searchLower) ||
                p.Summary.ToLower().Contains(searchLower) ||
                p.Description.ToLower().Contains(searchLower) ||
                p.ProjectTechnologies.Any(pt => pt.Technology.Name.ToLower().Contains(searchLower)));
        }

        var projects = await query
            .OrderByDescending(p => p.IsFeatured)
            .ThenBy(p => p.SortOrder)
            .ThenByDescending(p => p.UpdatedAtUtc)
            .Select(p => new ProjectCardViewModel
            {
                Id = p.Id,
                Title = p.Title,
                Slug = p.Slug,
                Summary = p.Summary,
                IsFeatured = p.IsFeatured,
                GitHubUrl = p.GitHubUrl,
                DemoUrl = p.DemoUrl,
                Technologies = p.ProjectTechnologies
                    .OrderBy(pt => pt.Technology.Name)
                    .Select(pt => pt.Technology.Name)
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        return new ProjectListViewModel
        {
            Search = normalizedSearch,
            SelectedTechnology = normalizedTech,
            AvailableTechnologies = availableTechnologies,
            Projects = projects
        };
    }

    public async Task<ProjectDetailViewModel?> GetPublishedProjectBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return null;
        }

        var normalizedSlug = slug.Trim();

        var project = await _dbContext.Projects
            .AsNoTracking()
            .Where(p => p.Status == ProjectStatus.Published && p.Slug == normalizedSlug)
            .Include(p => p.ProjectTechnologies)
                .ThenInclude(pt => pt.Technology)
            .Include(p => p.Images.OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(cancellationToken);

        if (project is null)
        {
            return null;
        }

        var technologyGroups = project.ProjectTechnologies
            .Select(pt => pt.Technology)
            .OrderBy(t => t.Category)
            .ThenBy(t => t.Name)
            .GroupBy(t => t.Category)
            .Select(g => new TechnologyGroupViewModel
            {
                Category = g.Key,
                Items = g.Select(t => t.Name).ToList()
            })
            .ToList();

        var screenshots = project.Images
            .OrderBy(i => i.SortOrder)
            .Select(i => new ProjectScreenshotViewModel
            {
                ImageUrl = i.ImageUrl,
                AltText = i.AltText
            })
            .ToList();

        return new ProjectDetailViewModel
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
            IsFeatured = project.IsFeatured,
            UpdatedAtUtc = project.UpdatedAtUtc,
            TechnologyGroups = technologyGroups,
            Screenshots = screenshots
        };
    }
}
