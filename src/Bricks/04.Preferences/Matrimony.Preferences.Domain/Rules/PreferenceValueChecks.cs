using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceValueChecks
{
    public const int MaximumValues = 50;

    public const int MaximumValueLength = 100;

    public static IEnumerable<string?> ListRangeProblems(PreferenceCriterion criterion, EffectivePreferenceField field) =>
        !PreferenceOperatorRules.UsesRange(criterion.Operator)
            ? []
            : [
                PreferenceOperatorRules.NeedsMinimum(criterion.Operator) && criterion.Minimum is null ? "needs a minimum value" : null,
                PreferenceOperatorRules.NeedsMaximum(criterion.Operator) && criterion.Maximum is null ? "needs a maximum value" : null,
                criterion.Minimum > criterion.Maximum ? "has a minimum greater than its maximum" : null,
                criterion.Minimum < 0 || criterion.Maximum < 0 ? "cannot be negative" : null,
                IsOutside(criterion.Minimum, field) || IsOutside(criterion.Maximum, field) ? $"must stay between {field.MinValue:0.##} and {field.MaxValue:0.##}" : null,
            ];

    public static IEnumerable<string?> ListValueProblems(PreferenceCriterion criterion, EffectivePreferenceField field) =>
        !PreferenceOperatorRules.UsesValues(criterion.Operator)
            ? []
            : [
                criterion.Values.Count == 0 ? "needs at least one value" : null,
                PreferenceOperatorRules.TakesSingleValue(criterion.Operator) && criterion.Values.Count > 1 ? "takes exactly one value" : null,
                criterion.Values.Count > MaximumValues ? $"can have at most {MaximumValues} values" : null,
                criterion.Values.Any(value => value.Length > MaximumValueLength) ? $"has a value longer than {MaximumValueLength} characters" : null,
                ListUnknownOptions(criterion, field.Definition) is { Count: > 0 } unknown ? $"has values that are not allowed: {string.Join(", ", unknown)}" : null,
            ];

    public static string? FindUnitProblem(PreferenceCriterion criterion, PreferenceFieldDefinition definition) =>
        definition.Units.Count > 0 && !definition.Units.Contains(criterion.Unit ?? string.Empty, StringComparer.OrdinalIgnoreCase)
            ? $"needs a currency: {string.Join(", ", definition.Units)}"
            : definition.Units.Count == 0 && criterion.Unit is not null && definition.Code != SharedKernel.Matching.PreferenceFieldCodes.Height
                ? "does not take a unit"
                : null;

    public static IReadOnlyList<string> ListUnknownOptions(PreferenceCriterion criterion, PreferenceFieldDefinition definition) =>
        definition.HasStrictOptions && criterion.Operator != PreferenceOperator.WithinRadius
            ? criterion.Values.Where(value => !definition.Options.Contains(value, StringComparer.OrdinalIgnoreCase)).ToList()
            : [];

    private static bool IsOutside(decimal? value, EffectivePreferenceField field) =>
        value is { } number && ((field.MinValue is { } minimum && number < minimum) || (field.MaxValue is { } maximum && number > maximum));
}
