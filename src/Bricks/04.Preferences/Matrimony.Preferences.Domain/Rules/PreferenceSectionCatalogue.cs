using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceSectionCatalogue
{
    public static readonly IReadOnlyList<PreferenceSectionDefinition> All =
    [
        new(PreferenceSectionCode.Basic, "Basic criteria", 25, true, 1),
        new(PreferenceSectionCode.Religion, "Religion & community", 10, true, 2),
        new(PreferenceSectionCode.Education, "Education", 15, true, 3),
        new(PreferenceSectionCode.Career, "Career & income", 15, true, 4),
        new(PreferenceSectionCode.Location, "Location", 15, true, 5),
        new(PreferenceSectionCode.Lifestyle, "Lifestyle", 10, false, 6),
        new(PreferenceSectionCode.Family, "Family", 5, false, 7),
        new(PreferenceSectionCode.Horoscope, "Horoscope", 5, false, 8),
        new(PreferenceSectionCode.Custom, "Additional criteria", 0, false, 9),
    ];

    public static PreferenceSectionDefinition Find(PreferenceSectionCode code) => All.First(section => section.Code == code);
}
