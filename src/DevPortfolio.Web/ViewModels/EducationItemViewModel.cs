using System.Globalization;

namespace DevPortfolio.Web.ViewModels;

public class EducationItemViewModel
{
    public int Id { get; init; }
    public string Institution { get; init; } = string.Empty;
    public string Degree { get; init; } = string.Empty;
    public string FieldOfStudy { get; init; } = string.Empty;
    public string? Gpa { get; init; }
    public string? Description { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public bool IsCurrent { get; init; }

    public string DateRangeLabel
    {
        get
        {
            var isThai = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("th", StringComparison.OrdinalIgnoreCase);
            var culture = isThai ? new CultureInfo("th-TH") : CultureInfo.InvariantCulture;
            var start = StartDate.ToString("MMM yyyy", culture);
            var end = IsCurrent || EndDate is null
                ? (isThai ? "ปัจจุบัน" : "Present")
                : EndDate.Value.ToString("MMM yyyy", culture);

            return $"{start} — {end}";
        }
    }
}

public class ExperiencePageViewModel
{
    public IReadOnlyList<ExperienceItemViewModel> Experiences { get; init; } = Array.Empty<ExperienceItemViewModel>();
    public IReadOnlyList<EducationItemViewModel> Educations { get; init; } = Array.Empty<EducationItemViewModel>();
}
