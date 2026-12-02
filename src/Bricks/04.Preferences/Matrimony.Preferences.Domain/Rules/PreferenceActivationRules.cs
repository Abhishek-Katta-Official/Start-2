using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceActivationRules
{
    public static IReadOnlyList<PreferenceCriterion> Prepare(PartnerPreference preference, IReadOnlyList<EffectivePreferenceField> fields, bool confirmExclusions)
    {
        EnsureActivatable(PreferenceEvaluator.Evaluate(preference.Criteria, fields));
        var publishable = PreferenceEvaluator.ListPublishable(preference.Criteria, fields);
        EnsureConfirmed(ListIncreasedExclusions(preference, publishable), confirmExclusions);
        return publishable;
    }

    public static IReadOnlyList<string> ListIncreasedExclusions(PartnerPreference preference, IReadOnlyList<PreferenceCriterion> publishable) =>
        preference.CurrentVersionNumber is null ? [] : PreferenceExclusionGrowth.ListIncreased(preference.PublishedCriteria, publishable);

    private static void EnsureActivatable(PreferenceEvaluation evaluation)
    {
        if (!evaluation.CanActivate) throw PreferenceErrors.CannotActivate(evaluation.ListBlocking());
    }

    private static void EnsureConfirmed(IReadOnlyList<string> increased, bool confirmExclusions)
    {
        if (increased.Count > 0 && !confirmExclusions) throw PreferenceErrors.ConfirmationRequired(increased);
    }
}
