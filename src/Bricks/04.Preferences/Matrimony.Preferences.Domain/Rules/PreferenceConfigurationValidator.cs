using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceConfigurationValidator
{
    public static IReadOnlyList<string> ListViolations(IReadOnlyList<PreferenceFieldOverride> overrides, IReadOnlyList<EffectivePreferenceField> parent) =>
        overrides.GroupBy(setting => setting.FieldCode, StringComparer.OrdinalIgnoreCase).Where(group => group.Count() > 1).Select(group => $"{group.Key}: appears more than once.")
            .Concat(overrides.Where(setting => PreferenceEvaluator.FindField(parent, setting.FieldCode) is null).Select(setting => $"{setting.FieldCode}: is not a supported preference field."))
            .Concat(overrides.SelectMany(setting => PreferenceEvaluator.FindField(parent, setting.FieldCode) is { } field ? PreferenceFieldGuardrails.ListViolations(field, setting) : []))
            .ToList();

    public static void Ensure(IReadOnlyList<PreferenceFieldOverride> overrides, IReadOnlyList<EffectivePreferenceField> parent)
    {
        var violations = ListViolations(overrides, parent);
        if (violations.Count > 0) throw PreferenceErrors.ConfigurationRejected(violations);
    }
}
