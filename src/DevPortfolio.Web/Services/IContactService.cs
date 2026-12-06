using DevPortfolio.Web.ViewModels;

namespace DevPortfolio.Web.Services;

public interface IContactService
{
    Task<int> SubmitMessageAsync(ContactFormViewModel input, CancellationToken cancellationToken = default);
}
