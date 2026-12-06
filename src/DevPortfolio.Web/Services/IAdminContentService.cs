using DevPortfolio.Web.Areas.Admin.ViewModels;

namespace DevPortfolio.Web.Services;

public interface IAdminContentService
{
    Task<IReadOnlyList<AdminExperienceListItemViewModel>> GetExperiencesAsync(CancellationToken cancellationToken = default);
    Task<ExperienceFormViewModel?> GetExperienceForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> CreateExperienceAsync(ExperienceFormViewModel model, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> UpdateExperienceAsync(int id, ExperienceFormViewModel model, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> DeleteExperienceAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AdminEducationListItemViewModel>> GetEducationsAsync(CancellationToken cancellationToken = default);
    Task<EducationFormViewModel?> GetEducationForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> CreateEducationAsync(EducationFormViewModel model, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> UpdateEducationAsync(int id, EducationFormViewModel model, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> DeleteEducationAsync(int id, CancellationToken cancellationToken = default);

    Task<AdminContactMessageListViewModel> GetMessagesAsync(bool unreadOnly = false, CancellationToken cancellationToken = default);
    Task<AdminContactMessageDetailViewModel?> GetMessageDetailsAsync(int id, bool markAsRead = true, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> ToggleMessageReadAsync(int id, CancellationToken cancellationToken = default);
    Task<AdminOperationResult> DeleteMessageAsync(int id, CancellationToken cancellationToken = default);
}
