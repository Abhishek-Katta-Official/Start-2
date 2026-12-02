using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceCriteriaDiff
{
    public static IReadOnlyList<PreferenceCriterionChange> List(IReadOnlyList<PreferenceCriterion> before, IReadOnlyList<PreferenceCriterion> after) =>
        after.Select(current => (Before: before.FirstOrDefault(previous => previous.Id == current.Id), After: current))
            .Where(pair => pair.Before is null || PreferenceCriterionMath.Signature(pair.Before) != PreferenceCriterionMath.Signature(pair.After))
            .Select(pair => new PreferenceCriterionChange(pair.After.FieldCode, pair.Before, pair.After))
            .Concat(before.Where(previous => after.All(current => current.Id != previous.Id)).Select(removed => new PreferenceCriterionChange(removed.FieldCode, removed, null)))
            .ToList();

    public static IReadOnlyList<string> ListFieldCodes(IReadOnlyList<PreferenceCriterionChange> changes) =>
        changes.Select(change => change.FieldCode).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
}
