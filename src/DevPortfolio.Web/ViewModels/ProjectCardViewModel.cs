namespace DevPortfolio.Web.ViewModels;

public class ProjectCardViewModel
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public bool IsFeatured { get; init; }
    public string? GitHubUrl { get; init; }
    public string? DemoUrl { get; init; }
    public IReadOnlyList<string> Technologies { get; init; } = Array.Empty<string>();
}
