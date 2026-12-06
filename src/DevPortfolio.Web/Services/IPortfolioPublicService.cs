using DevPortfolio.Web.ViewModels;

namespace DevPortfolio.Web.Services;

public interface IPortfolioPublicService
{
    Task<HomeViewModel> GetHomePageDataAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ExperienceItemViewModel>> GetExperiencesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EducationItemViewModel>> GetEducationsAsync(CancellationToken cancellationToken = default);
    Task<ProjectListViewModel> GetPublishedProjectsAsync(
        string? search = null,
        string? technology = null,
        CancellationToken cancellationToken = default);
    Task<ProjectDetailViewModel?> GetPublishedProjectBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);
}
