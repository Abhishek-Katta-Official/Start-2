using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceChangeRules
{
    public static void EnsureAllowed(IReadOnlyList<PreferenceCriterionChange> changes, IReadOnlyList<PreferenceCriterion> published, IReadOnlyList<EffectivePreferenceField> fields, PreferenceActor actor)
    {
        var issues = changes.Where(change => change.After is not null).SelectMany(change => PreferenceCriterionValidation.ListIssues(change.After!, PreferenceEvaluator.FindField(fields, change.FieldCode))).ToList();
        if (issues.Count > 0) throw PreferenceErrors.InvalidCriteria(issues.Select(issue => issue.Describe()).ToList());
        var blocked = actor.IsStaff ? PreferenceNegotiationRules.ListBlocked(changes, published) : [];
        if (blocked.Count > 0) throw PreferenceErrors.NonNegotiable(blocked);
    }
}
