using DevPortfolio.Web.Areas.Admin.ViewModels;
using DevPortfolio.Web.Data;
using DevPortfolio.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace DevPortfolio.Web.Services;

public class AdminContentService : IAdminContentService
{
    private readonly ApplicationDbContext _dbContext;

    public AdminContentService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<AdminExperienceListItemViewModel>> GetExperiencesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Experiences
            .AsNoTracking()
            .OrderByDescending(e => e.IsCurrent)
            .ThenByDescending(e => e.StartDate)
            .ThenBy(e => e.SortOrder)
            .Select(e => new AdminExperienceListItemViewModel
            {
                Id = e.Id,
                Company = e.Company,
                Position = e.Position,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                IsCurrent = e.IsCurrent,
                SortOrder = e.SortOrder
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ExperienceFormViewModel?> GetExperienceForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Experiences
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (entity is null)
        {
            return null;
        }

        return new ExperienceFormViewModel
        {
            Id = entity.Id,
            Company = entity.Company,
            Position = entity.Position,
            Description = entity.Description,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            IsCurrent = entity.IsCurrent,
            SortOrder = entity.SortOrder
        };
    }

    public async Task<AdminOperationResult> CreateExperienceAsync(ExperienceFormViewModel model, CancellationToken cancellationToken = default)
    {
        var endDate = model.IsCurrent ? null : model.EndDate;
        if (endDate.HasValue && endDate.Value < model.StartDate)
        {
            return new AdminOperationResult(false, "End date cannot be earlier than start date.");
        }

        var entity = new Experience
        {
            Company = model.Company.Trim(),
            Position = model.Position.Trim(),
            Description = model.Description.Trim(),
            StartDate = model.StartDate,
            EndDate = endDate,
            IsCurrent = model.IsCurrent,
            SortOrder = model.SortOrder
        };

        _dbContext.Experiences.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true, EntityId: entity.Id);
    }

    public async Task<AdminOperationResult> UpdateExperienceAsync(int id, ExperienceFormViewModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Experiences.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity is null)
        {
            return new AdminOperationResult(false, "Experience entry was not found.");
        }

        var endDate = model.IsCurrent ? null : model.EndDate;
        if (endDate.HasValue && endDate.Value < model.StartDate)
        {
            return new AdminOperationResult(false, "End date cannot be earlier than start date.");
        }

        entity.Company = model.Company.Trim();
        entity.Position = model.Position.Trim();
        entity.Description = model.Description.Trim();
        entity.StartDate = model.StartDate;
        entity.EndDate = endDate;
        entity.IsCurrent = model.IsCurrent;
        entity.SortOrder = model.SortOrder;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true, EntityId: entity.Id);
    }

    public async Task<AdminOperationResult> DeleteExperienceAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Experiences.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity is null)
        {
            return new AdminOperationResult(false, "Experience entry was not found.");
        }

        _dbContext.Experiences.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true);
    }

    public async Task<IReadOnlyList<AdminEducationListItemViewModel>> GetEducationsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Educations
            .AsNoTracking()
            .OrderByDescending(e => e.IsCurrent)
            .ThenByDescending(e => e.StartDate)
            .ThenBy(e => e.SortOrder)
            .Select(e => new AdminEducationListItemViewModel
            {
                Id = e.Id,
                Institution = e.Institution,
                Degree = e.Degree,
                FieldOfStudy = e.FieldOfStudy,
                Gpa = e.Gpa,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                IsCurrent = e.IsCurrent,
                SortOrder = e.SortOrder
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<EducationFormViewModel?> GetEducationForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Educations
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (entity is null)
        {
            return null;
        }

        return new EducationFormViewModel
        {
            Id = entity.Id,
            Institution = entity.Institution,
            Degree = entity.Degree,
            FieldOfStudy = entity.FieldOfStudy,
            Gpa = entity.Gpa,
            Description = entity.Description,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            IsCurrent = entity.IsCurrent,
            SortOrder = entity.SortOrder
        };
    }

    public async Task<AdminOperationResult> CreateEducationAsync(EducationFormViewModel model, CancellationToken cancellationToken = default)
    {
        var endDate = model.IsCurrent ? null : model.EndDate;
        if (endDate.HasValue && endDate.Value < model.StartDate)
        {
            return new AdminOperationResult(false, "End date cannot be earlier than start date.");
        }

        var entity = new Education
        {
            Institution = model.Institution.Trim(),
            Degree = model.Degree.Trim(),
            FieldOfStudy = model.FieldOfStudy.Trim(),
            Gpa = string.IsNullOrWhiteSpace(model.Gpa) ? null : model.Gpa.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            StartDate = model.StartDate,
            EndDate = endDate,
            IsCurrent = model.IsCurrent,
            SortOrder = model.SortOrder
        };

        _dbContext.Educations.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true, EntityId: entity.Id);
    }

    public async Task<AdminOperationResult> UpdateEducationAsync(int id, EducationFormViewModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Educations.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity is null)
        {
            return new AdminOperationResult(false, "Education entry was not found.");
        }

        var endDate = model.IsCurrent ? null : model.EndDate;
        if (endDate.HasValue && endDate.Value < model.StartDate)
        {
            return new AdminOperationResult(false, "End date cannot be earlier than start date.");
        }

        entity.Institution = model.Institution.Trim();
        entity.Degree = model.Degree.Trim();
        entity.FieldOfStudy = model.FieldOfStudy.Trim();
        entity.Gpa = string.IsNullOrWhiteSpace(model.Gpa) ? null : model.Gpa.Trim();
        entity.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        entity.StartDate = model.StartDate;
        entity.EndDate = endDate;
        entity.IsCurrent = model.IsCurrent;
        entity.SortOrder = model.SortOrder;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true, EntityId: entity.Id);
    }

    public async Task<AdminOperationResult> DeleteEducationAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Educations.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity is null)
        {
            return new AdminOperationResult(false, "Education entry was not found.");
        }

        _dbContext.Educations.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true);
    }

    public async Task<AdminContactMessageListViewModel> GetMessagesAsync(
        bool unreadOnly = false,
        CancellationToken cancellationToken = default)
    {
        var totalCount = await _dbContext.ContactMessages.CountAsync(cancellationToken);
        var unreadCount = await _dbContext.ContactMessages.CountAsync(m => !m.IsRead, cancellationToken);

        var query = _dbContext.ContactMessages.AsNoTracking();
        if (unreadOnly)
        {
            query = query.Where(m => !m.IsRead);
        }

        var messages = await query
            .OrderBy(m => m.IsRead)
            .ThenByDescending(m => m.CreatedAtUtc)
            .Select(m => new AdminContactMessageListItemViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Subject = m.Subject,
                CreatedAtUtc = m.CreatedAtUtc,
                IsRead = m.IsRead
            })
            .ToListAsync(cancellationToken);

        return new AdminContactMessageListViewModel
        {
            UnreadOnly = unreadOnly,
            TotalCount = totalCount,
            UnreadCount = unreadCount,
            Messages = messages
        };
    }

    public async Task<AdminContactMessageDetailViewModel?> GetMessageDetailsAsync(
        int id,
        bool markAsRead = true,
        CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.ContactMessages.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        if (markAsRead && !entity.IsRead)
        {
            entity.IsRead = true;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return new AdminContactMessageDetailViewModel
        {
            Id = entity.Id,
            Name = entity.Name,
            Email = entity.Email,
            Subject = entity.Subject,
            Message = entity.Message,
            CreatedAtUtc = entity.CreatedAtUtc,
            IsRead = entity.IsRead
        };
    }

    public async Task<AdminOperationResult> ToggleMessageReadAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.ContactMessages.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (entity is null)
        {
            return new AdminOperationResult(false, "Contact message was not found.");
        }

        entity.IsRead = !entity.IsRead;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true, EntityId: entity.Id);
    }

    public async Task<AdminOperationResult> DeleteMessageAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.ContactMessages.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        if (entity is null)
        {
            return new AdminOperationResult(false, "Contact message was not found.");
        }

        _dbContext.ContactMessages.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new AdminOperationResult(true);
    }
}
