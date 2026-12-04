using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Tests;

public static class PreferenceTestData
{
    public static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    public static readonly IReadOnlyList<EffectivePreferenceField> Fields = PreferenceFieldConfigurationRules.Resolve([]);

    public static PreferenceCriterion Range(string fieldCode, PreferenceMatchMode mode, decimal? minimum, decimal? maximum) =>
        new(Guid.CreateVersion7(), fieldCode, mode, minimum is null ? PreferenceOperator.LessThan : maximum is null ? PreferenceOperator.GreaterThan : PreferenceOperator.Between, [], minimum, maximum, null, null, 50, true, true, false, null);

    public static PreferenceCriterion List(string fieldCode, PreferenceMatchMode mode, params string[] values) =>
        new(Guid.CreateVersion7(), fieldCode, mode, PreferenceOperator.In, values, null, null, null, null, 50, true, true, false, null);

    public static PreferenceCriterion NoPreference(string fieldCode) => List(fieldCode, PreferenceMatchMode.Preferred) with { IsNoPreference = true };

    public static IReadOnlyList<PreferenceCriterion> Basics() =>
        [Range(PreferenceFieldCodes.Age, PreferenceMatchMode.MustHave, 25, 30), List(PreferenceFieldCodes.MaritalStatus, PreferenceMatchMode.MustHave, "NeverMarried")];

    public static PartnerPreference Draft(IReadOnlyList<PreferenceCriterion> criteria)
    {
        var preference = PartnerPreference.Create(Guid.CreateVersion7(), Guid.CreateVersion7(), "PREF-000001", null, null);
        preference.ReplaceCriteria(criteria, PreferenceCompletion.Calculate(criteria, Fields));
        return preference;
    }

    public static PartnerPreference Active(IReadOnlyList<PreferenceCriterion> criteria)
    {
        var preference = Draft(criteria);
        preference.Publish(criteria, Now);
        return preference;
    }

    public static EffectivePreferenceField Field(IReadOnlyList<EffectivePreferenceField> fields, string code) => PreferenceEvaluator.FindField(fields, code)!;

    public static PreferenceFieldOverride Override(string fieldCode) => new(fieldCode, null, null, null, null, null, null, null, null, null, null, null, null, null, null);
}
