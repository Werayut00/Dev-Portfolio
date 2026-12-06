namespace DevPortfolio.Web.ViewModels;

public class ProjectScreenshotViewModel
{
    public string ImageUrl { get; init; } = string.Empty;
    public string AltText { get; init; } = string.Empty;
}

public class ProjectDetailViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? ProblemStatement { get; init; }
    public string? Solution { get; init; }
    public string? Responsibilities { get; init; }
    public string? Architecture { get; init; }
    public string? DatabaseDesign { get; init; }
    public string? ChallengesAndLessons { get; init; }
    public string? GitHubUrl { get; init; }
    public string? DemoUrl { get; init; }
    public bool IsFeatured { get; init; }
    public DateTime UpdatedAtUtc { get; init; }

    public IReadOnlyList<TechnologyGroupViewModel> TechnologyGroups { get; init; } = Array.Empty<TechnologyGroupViewModel>();
    public IReadOnlyList<ProjectScreenshotViewModel> Screenshots { get; init; } = Array.Empty<ProjectScreenshotViewModel>();
}
