using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace DevPortfolio.Web.Areas.Admin.ViewModels;

public class AdminExperienceListItemViewModel
{
    public int Id { get; init; }
    public string Company { get; init; } = string.Empty;
    public string Position { get; init; } = string.Empty;
    public DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public bool IsCurrent { get; init; }
    public int SortOrder { get; init; }

    public string DateRangeLabel
    {
        get
        {
            var start = StartDate.ToString("MMM yyyy", CultureInfo.InvariantCulture);
            var end = IsCurrent || EndDate is null
                ? "Present"
                : EndDate.Value.ToString("MMM yyyy", CultureInfo.InvariantCulture);
            return $"{start} — {end}";
        }
    }
}

public class ExperienceFormViewModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Company name is required.")]
    [StringLength(150)]
    public string Company { get; set; } = string.Empty;

    [Required(ErrorMessage = "Position title is required.")]
    [StringLength(150)]
    public string Position { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Start date is required.")]
    [Display(Name = "Start Date")]
    [DataType(DataType.Date)]
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    [Display(Name = "End Date")]
    [DataType(DataType.Date)]
    public DateOnly? EndDate { get; set; }

    [Display(Name = "I currently work here")]
    public bool IsCurrent { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Sort Order")]
    public int SortOrder { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!IsCurrent && EndDate.HasValue && EndDate.Value < StartDate)
        {
            yield return new ValidationResult(
                "End date cannot be earlier than start date.",
                new[] { nameof(EndDate) });
        }
    }
}

public class AdminContactMessageListItemViewModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public bool IsRead { get; init; }
}

public class AdminContactMessageListViewModel
{
    public bool UnreadOnly { get; init; }
    public int TotalCount { get; init; }
    public int UnreadCount { get; init; }
    public IReadOnlyList<AdminContactMessageListItemViewModel> Messages { get; init; } =
        Array.Empty<AdminContactMessageListItemViewModel>();
}

public class AdminContactMessageDetailViewModel
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Subject { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public bool IsRead { get; init; }
}

public class AdminEducationListItemViewModel
{
    public int Id { get; init; }
    public string Institution { get; init; } = string.Empty;
    public string Degree { get; init; } = string.Empty;
    public string FieldOfStudy { get; init; } = string.Empty;
    public string? Gpa { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public bool IsCurrent { get; init; }
    public int SortOrder { get; init; }

    public string DateRangeLabel
    {
        get
        {
            var start = StartDate.ToString("MMM yyyy", CultureInfo.InvariantCulture);
            var end = IsCurrent || EndDate is null
                ? "Present"
                : EndDate.Value.ToString("MMM yyyy", CultureInfo.InvariantCulture);
            return $"{start} — {end}";
        }
    }
}

public class EducationFormViewModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Institution name is required.")]
    [StringLength(180)]
    [Display(Name = "Institution")]
    public string Institution { get; set; } = string.Empty;

    [Required(ErrorMessage = "Degree is required.")]
    [StringLength(150)]
    [Display(Name = "Degree")]
    public string Degree { get; set; } = string.Empty;

    [Required(ErrorMessage = "Field of study is required.")]
    [StringLength(150)]
    [Display(Name = "Field of Study")]
    public string FieldOfStudy { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "GPA (optional)")]
    public string? Gpa { get; set; }

    [Display(Name = "Description / Coursework (optional)")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    [Display(Name = "Start Date")]
    [DataType(DataType.Date)]
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    [Display(Name = "End Date")]
    [DataType(DataType.Date)]
    public DateOnly? EndDate { get; set; }

    [Display(Name = "Currently studying here")]
    public bool IsCurrent { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Sort Order")]
    public int SortOrder { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!IsCurrent && EndDate.HasValue && EndDate.Value < StartDate)
        {
            yield return new ValidationResult(
                "End date cannot be earlier than start date.",
                new[] { nameof(EndDate) });
        }
    }
}
