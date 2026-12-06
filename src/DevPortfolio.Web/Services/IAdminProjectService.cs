using DevPortfolio.Web.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Http;

namespace DevPortfolio.Web.Services;

public record AdminOperationResult(bool Succeeded, string? ErrorMessage = null, int? EntityId = null);

public interface IAdminProjectService
{
    Task<AdminDashboardViewModel> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminProjectListItemViewModel>> GetProjectsAsync(CancellationToken cancellationToken = default);
    Task<ProjectFormViewModel> BuildEmptyProjectFormAsync(CancellationToken cancellationToken = default);
    Task<ProjectFormViewModel?> GetProjectForEditAsync(int id, CancellationToken cancellationToken = default);
    Task PopulateProjectFormLookupsAsync(ProjectFormViewModel model, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> CreateProjectAsync(ProjectFormViewModel model, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> UpdateProjectAsync(int id, ProjectFormViewModel model, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> ToggleProjectStatusAsync(int id, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> DeleteProjectAsync(int id, CancellationToken cancellationToken = default);

    Task<AdminOperationResult> AddProjectImageAsync(
        int projectId,
        IFormFile file,
        string altText,
        int sortOrder,
        CancellationToken cancellationToken = default);
    Task<AdminOperationResult> DeleteProjectImageAsync(int imageId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AdminTechnologyListItemViewModel>> GetTechnologiesAsync(CancellationToken cancellationToken = default);
    Task<TechnologyFormViewModel?> GetTechnologyForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> CreateTechnologyAsync(TechnologyFormViewModel model, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> UpdateTechnologyAsync(int id, TechnologyFormViewModel model, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> DeleteTechnologyAsync(int id, CancellationToken cancellationToken = default);
}
