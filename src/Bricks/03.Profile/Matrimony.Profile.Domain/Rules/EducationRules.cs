using Matrimony.Profile.Domain.Sections;

namespace Matrimony.Profile.Domain.Rules;

public static class EducationRules
{
    public const int EarliestCompletionYear = 1950;

    public const int MaximumYearsAhead = 6;

    public const int MaximumRecords = 10;

    public static EducationDetails EnsureValid(EducationDetails details, DateOnly today)
    {
        FieldChecks.EnsureAll(
            (details.Level is null, "education.level", "Choose the education level."),
            (details.CompletionYear is { } year && (year < EarliestCompletionYear || year > today.Year + MaximumYearsAhead), "education.completionYear", $"Completion year must be between {EarliestCompletionYear} and {today.Year + MaximumYearsAhead}."),
            (!details.IsCurrentlyStudying && details.CompletionYear > today.Year, "education.completionYear", "A finished qualification cannot end in a future year."));
        return details;
    }
}
