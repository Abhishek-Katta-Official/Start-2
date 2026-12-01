using Matrimony.Preferences.Domain.Criteria;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Domain.Rules;

public static class PartnerCriteriaRules
{
    public static PartnerCriteria EnsureValid(PartnerCriteria criteria)
    {
        EnsureRange(criteria.MinAge, criteria.MaxAge, 18, 80, "Age");
        EnsureRange(criteria.MinHeightCm, criteria.MaxHeightCm, 120, 230, "Height");
        EnsureKnownMustHaves(criteria.ListMustHaves());
        return criteria;
    }

    private static void EnsureRange(int? minimum, int? maximum, int lowest, int highest, string label)
    {
        if (IsOutside(minimum, lowest, highest) || IsOutside(maximum, lowest, highest))
        {
            throw new BusinessRuleException("preferences.out_of_range", $"{label} must be between {lowest} and {highest}.");
        }
        if (minimum > maximum)
        {
            throw new BusinessRuleException("preferences.invalid_range", $"Minimum {label.ToLowerInvariant()} cannot be greater than the maximum.");
        }
    }

    private static void EnsureKnownMustHaves(IReadOnlyList<string> mustHaves)
    {
        var unknown = mustHaves.Where(value => !MustHaveCriteria.All.Contains(value, StringComparer.OrdinalIgnoreCase)).ToList();
        if (unknown.Count > 0)
        {
            throw new BusinessRuleException("preferences.unknown_must_have", "Must Have can only include the listed preference criteria.", unknown);
        }
    }

    private static bool IsOutside(int? value, int lowest, int highest) => value is { } number && (number < lowest || number > highest);
}
