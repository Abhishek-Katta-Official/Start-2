using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceExclusionGrowth
{
    public static IReadOnlyList<string> ListIncreased(IReadOnlyList<PreferenceCriterion> published, IReadOnlyList<PreferenceCriterion> draft) =>
        draft.Where(criterion => criterion.IsHardCondition && !IsCoveredBy(criterion, published))
            .Select(criterion => criterion.FieldCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static bool IsCoveredBy(PreferenceCriterion criterion, IReadOnlyList<PreferenceCriterion> published) =>
        published.Where(previous => previous.IsHardCondition && previous.IsExclusion == criterion.IsExclusion && string.Equals(previous.FieldCode, criterion.FieldCode, StringComparison.OrdinalIgnoreCase))
            .Any(previous => criterion.IsExclusion ? PreferenceCriterionMath.Contains(previous, criterion) : PreferenceCriterionMath.Contains(criterion, previous));
}
