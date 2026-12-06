using System.ComponentModel.DataAnnotations;
using DevPortfolio.Web.Areas.Admin.ViewModels;
using DevPortfolio.Web.Data;
using DevPortfolio.Web.Models;
using DevPortfolio.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Tests.Services;

public class AdminContentServiceTests
{
    private static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"AdminContentTests_{Guid.NewGuid():N}")
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public void ExperienceFormViewModel_EndDateBeforeStartDate_FailsValidation()
    {
        var model = new ExperienceFormViewModel
        {
            Company = "Example Corp",
            Position = "Developer",
            Description = "Worked on backend systems.",
            StartDate = new DateOnly(2025, 6, 1),
            EndDate = new DateOnly(2025, 1, 1),
            IsCurrent = false
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(ExperienceFormViewModel.EndDate)));
    }

    [Fact]
    public async Task ExperienceCrud_ClearsEndDateWhenCurrent_AndRejectsInvalidDateRange()
    {
        await using var context = CreateInMemoryContext();
        var service = new AdminContentService(context);

        var invalid = await service.CreateExperienceAsync(new ExperienceFormViewModel
        {
            Company = "Acme",
            Position = "Engineer",
            Description = "Desc",
            StartDate = new DateOnly(2025, 5, 1),
            EndDate = new DateOnly(2024, 5, 1),
            IsCurrent = false
        });
        Assert.False(invalid.Succeeded);

        var created = await service.CreateExperienceAsync(new ExperienceFormViewModel
        {
            Company = "  Dev Studio ",
            Position = " C# Developer ",
            Description = " Built MVC apps. ",
            StartDate = new DateOnly(2025, 1, 1),
            EndDate = new DateOnly(2025, 12, 1),
            IsCurrent = true
        });
        Assert.True(created.Succeeded);

        var stored = await context.Experiences.SingleAsync(e => e.Id == created.EntityId!.Value);
        Assert.Equal("Dev Studio", stored.Company);
        Assert.Null(stored.EndDate);
        Assert.True(stored.IsCurrent);

        var updated = await service.UpdateExperienceAsync(stored.Id, new ExperienceFormViewModel
        {
            Company = "Dev Studio",
            Position = "Backend Developer",
            Description = "Updated responsibilities.",
            StartDate = new DateOnly(2025, 1, 1),
            EndDate = new DateOnly(2026, 3, 1),
            IsCurrent = false
        });
        Assert.True(updated.Succeeded);

        var afterUpdate = await context.Experiences.SingleAsync(e => e.Id == stored.Id);
        Assert.Equal(new DateOnly(2026, 3, 1), afterUpdate.EndDate);
        Assert.False(afterUpdate.IsCurrent);

        var deleted = await service.DeleteExperienceAsync(stored.Id);
        Assert.True(deleted.Succeeded);
        Assert.Empty(await context.Experiences.ToListAsync());
    }

    [Fact]
    public async Task ContactMessages_FilterMarkReadToggleAndDelete_WorkAsExpected()
    {
        await using var context = CreateInMemoryContext();
        context.ContactMessages.AddRange(
            new ContactMessage
            {
                Name = "Recruiter One",
                Email = "one@example.com",
                Subject = "Unread inquiry",
                Message = "Interested in discussing a .NET role.",
                IsRead = false,
                CreatedAtUtc = DateTime.UtcNow.AddMinutes(-10)
            },
            new ContactMessage
            {
                Name = "Recruiter Two",
                Email = "two@example.com",
                Subject = "Read inquiry",
                Message = "Already reviewed.",
                IsRead = true,
                CreatedAtUtc = DateTime.UtcNow.AddHours(-2)
            });
        await context.SaveChangesAsync();

        var service = new AdminContentService(context);

        var unreadList = await service.GetMessagesAsync(unreadOnly: true);
        Assert.Equal(2, unreadList.TotalCount);
        Assert.Equal(1, unreadList.UnreadCount);
        var unreadItem = Assert.Single(unreadList.Messages);

        var details = await service.GetMessageDetailsAsync(unreadItem.Id, markAsRead: true);
        Assert.NotNull(details);
        Assert.True(details.IsRead);

        var toggle = await service.ToggleMessageReadAsync(unreadItem.Id);
        Assert.True(toggle.Succeeded);
        var reloaded = await context.ContactMessages.SingleAsync(m => m.Id == unreadItem.Id);
        Assert.False(reloaded.IsRead);

        var delete = await service.DeleteMessageAsync(unreadItem.Id);
        Assert.True(delete.Succeeded);
        Assert.Equal(1, await context.ContactMessages.CountAsync());
    }

    [Fact]
    public async Task EducationCrud_ValidatesDateRangeClearsEndDateWhenCurrentAndUpdates()
    {
        await using var context = CreateInMemoryContext();
        var service = new AdminContentService(context);

        var invalid = await service.CreateEducationAsync(new EducationFormViewModel
        {
            Institution = "Sample University",
            Degree = "B.Sc.",
            FieldOfStudy = "Computer Science",
            StartDate = new DateOnly(2024, 6, 1),
            EndDate = new DateOnly(2023, 5, 1),
            IsCurrent = false
        });
        Assert.False(invalid.Succeeded);

        var created = await service.CreateEducationAsync(new EducationFormViewModel
        {
            Institution = "  Sample University  ",
            Degree = " B.Sc. ",
            FieldOfStudy = " Computer Science ",
            Gpa = " 3.60 ",
            StartDate = new DateOnly(2022, 6, 1),
            EndDate = new DateOnly(2026, 3, 1),
            IsCurrent = true
        });
        Assert.True(created.Succeeded);

        var stored = await context.Educations.SingleAsync(e => e.Id == created.EntityId!.Value);
        Assert.Equal("Sample University", stored.Institution);
        Assert.Equal("3.60", stored.Gpa);
        Assert.Null(stored.EndDate);
        Assert.True(stored.IsCurrent);

        var updated = await service.UpdateEducationAsync(stored.Id, new EducationFormViewModel
        {
            Institution = "Sample University",
            Degree = "Bachelor of Science",
            FieldOfStudy = "Software Engineering",
            Gpa = "3.65",
            StartDate = new DateOnly(2022, 6, 1),
            EndDate = new DateOnly(2026, 3, 1),
            IsCurrent = false
        });
        Assert.True(updated.Succeeded);

        var afterUpdate = await context.Educations.SingleAsync(e => e.Id == stored.Id);
        Assert.Equal(new DateOnly(2026, 3, 1), afterUpdate.EndDate);
        Assert.False(afterUpdate.IsCurrent);

        var deleted = await service.DeleteEducationAsync(stored.Id);
        Assert.True(deleted.Succeeded);
        Assert.Empty(await context.Educations.ToListAsync());
    }
}
