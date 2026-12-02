using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceNegotiationRules
{
    public static IReadOnlyList<string> ListBlocked(IReadOnlyList<PreferenceCriterionChange> changes, IReadOnlyList<PreferenceCriterion> published) =>
        changes.Where(change => change.Before is { } before && (!before.IsNegotiable || published.Any(previous => previous.Id == before.Id && !previous.IsNegotiable)))
            .Select(change => change.FieldCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}
