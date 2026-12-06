using System.Globalization;

namespace DevPortfolio.Web.ViewModels;

public class ExperienceItemViewModel
{
    public int Id { get; init; }
    public string Company { get; init; } = string.Empty;
    public string Position { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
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
