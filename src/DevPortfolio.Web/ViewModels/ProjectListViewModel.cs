namespace DevPortfolio.Web.ViewModels;

public class ProjectListViewModel
{
    public string? Search { get; init; }
    public string? SelectedTechnology { get; init; }
    public IReadOnlyList<string> AvailableTechnologies { get; init; } = Array.Empty<string>();
    public IReadOnlyList<ProjectCardViewModel> Projects { get; init; } = Array.Empty<ProjectCardViewModel>();

    public bool HasActiveFilters =>
        !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrWhiteSpace(SelectedTechnology);
}
