using System.Text;
using System.Text.RegularExpressions;

namespace DevPortfolio.Web.Services;

public static partial class SlugHelper
{
    [GeneratedRegex(@"[^a-z0-9\s-]", RegexOptions.Compiled)]
    private static partial Regex InvalidCharsRegex();

    [GeneratedRegex(@"[\s-]+", RegexOptions.Compiled)]
    private static partial Regex MultiDashRegex();

    public static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var normalized = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormKD);
        normalized = InvalidCharsRegex().Replace(normalized, string.Empty);
        normalized = MultiDashRegex().Replace(normalized, "-");
        return normalized.Trim('-');
    }
}
