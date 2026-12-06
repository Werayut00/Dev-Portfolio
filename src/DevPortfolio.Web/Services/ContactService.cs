using DevPortfolio.Web.Data;
using DevPortfolio.Web.Models;
using DevPortfolio.Web.ViewModels;

namespace DevPortfolio.Web.Services;

public class ContactService : IContactService
{
    private readonly ApplicationDbContext _dbContext;

    public ContactService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> SubmitMessageAsync(ContactFormViewModel input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var message = new ContactMessage
        {
            Name = input.Name.Trim(),
            Email = input.Email.Trim(),
            Subject = input.Subject.Trim(),
            Message = input.Message.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            IsRead = false
        };

        _dbContext.ContactMessages.Add(message);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return message.Id;
    }
}
