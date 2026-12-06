using System.ComponentModel.DataAnnotations;
using DevPortfolio.Web.ViewModels;

namespace DevPortfolio.Tests.ViewModels;

public class PublicViewModelTests
{
    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }

    [Fact]
    public void ContactFormViewModel_ValidInput_PassesValidation()
    {
        var model = new ContactFormViewModel
        {
            Name = "Jane Recruiter",
            Email = "jane@company.example",
            Subject = "ASP.NET Core Role",
            Message = "Hello, we would like to discuss a backend C# developer position."
        };

        var results = Validate(model);

        Assert.Empty(results);
    }

    [Fact]
    public void ContactFormViewModel_InvalidEmailAndShortMessage_FailsValidation()
    {
        var model = new ContactFormViewModel
        {
            Name = "Jane",
            Email = "not-an-email",
            Subject = "Hello",
            Message = "Too short"
        };

        var results = Validate(model);

        Assert.Contains(results, r => r.MemberNames.Contains(nameof(ContactFormViewModel.Email)));
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(ContactFormViewModel.Message)));
    }

    [Fact]
    public void ContactFormViewModel_MissingRequiredFields_FailsValidation()
    {
        var model = new ContactFormViewModel();

        var results = Validate(model);

        Assert.Equal(4, results.Count);
    }

    [Fact]
    public void ExperienceItemViewModel_DateRangeLabel_FormatsCurrentAndPastRoles()
    {
        var currentRole = new ExperienceItemViewModel
        {
            StartDate = new DateOnly(2025, 3, 1),
            IsCurrent = true
        };

        var pastRole = new ExperienceItemViewModel
        {
            StartDate = new DateOnly(2023, 6, 1),
            EndDate = new DateOnly(2025, 2, 1),
            IsCurrent = false
        };

        Assert.Equal("Mar 2025 — Present", currentRole.DateRangeLabel);
        Assert.Equal("Jun 2023 — Feb 2025", pastRole.DateRangeLabel);
    }
}
