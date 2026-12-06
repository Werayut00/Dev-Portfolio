namespace DevPortfolio.Web.Models;

public class Project
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ProblemStatement { get; set; }
    public string? Solution { get; set; }
    public string? Responsibilities { get; set; }
    public string? Architecture { get; set; }
    public string? DatabaseDesign { get; set; }
    public string? ChallengesAndLessons { get; set; }
    public string? GitHubUrl { get; set; }
    public string? DemoUrl { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Draft;
    public bool IsFeatured { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<ProjectTechnology> ProjectTechnologies { get; set; } = new List<ProjectTechnology>();
    public ICollection<ProjectImage> Images { get; set; } = new List<ProjectImage>();
}
