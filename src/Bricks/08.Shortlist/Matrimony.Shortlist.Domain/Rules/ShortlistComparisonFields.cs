using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistComparisonFields
{
    public const string Compatibility = "compatibility";

    public const string InterestStatus = "interest";

    public static readonly IReadOnlyList<ShortlistComparisonField> All =
    [
        new("age", "Age", ShortlistFieldVisibility.Profile),
        new("height", "Height", ShortlistFieldVisibility.Profile),
        new("maritalStatus", "Marital status", ShortlistFieldVisibility.Profile),
        new("religion", "Religion", ShortlistFieldVisibility.Profile),
        new("motherTongue", "Mother tongue", ShortlistFieldVisibility.Profile),
        new("location", "Location", ShortlistFieldVisibility.Profile),
        new("education", "Education", ShortlistFieldVisibility.Profile),
        new("occupation", "Occupation", ShortlistFieldVisibility.Profile),
        new("income", "Income range", ShortlistFieldVisibility.Connection),
        new("family", "Family background", ShortlistFieldVisibility.Profile),
        new("diet", "Diet", ShortlistFieldVisibility.Profile),
        new("smoking", "Smoking", ShortlistFieldVisibility.Profile),
        new("drinking", "Drinking", ShortlistFieldVisibility.Profile),
        new("horoscope", "Horoscope", ShortlistFieldVisibility.Connection),
        new(Compatibility, "Compatibility", ShortlistFieldVisibility.Matching),
        new(InterestStatus, "Interest", ShortlistFieldVisibility.Interest),
    ];
}
