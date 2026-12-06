namespace DevPortfolio.Web.ViewModels;

public class TechnologyGroupViewModel
{
    public string Category { get; init; } = string.Empty;
    public IReadOnlyList<string> Items { get; init; } = Array.Empty<string>();
}

public class HomeViewModel
{
    public IReadOnlyList<ProjectCardViewModel> FeaturedProjects { get; init; } = Array.Empty<ProjectCardViewModel>();
    public IReadOnlyList<ExperienceItemViewModel> RecentExperiences { get; init; } = Array.Empty<ExperienceItemViewModel>();
    public IReadOnlyList<TechnologyGroupViewModel> PrimaryTechnologies { get; init; } = Array.Empty<TechnologyGroupViewModel>();
}
