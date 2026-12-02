using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceCriterionFormatter
{
    public static string DescribeValue(PreferenceCriterion criterion) =>
        criterion.IsNoPreference ? "No preference"
        : criterion.Operator == PreferenceOperator.WithinRadius ? $"within {criterion.Maximum:0.##} km of {string.Join(", ", criterion.Values)}"
        : PreferenceCriterionMath.IsRange(criterion) ? DescribeRange(criterion)
        : criterion.Values is ["true"] ? "Yes"
        : criterion.Values is ["false"] ? "No"
        : $"{(criterion.IsExclusion && criterion.MatchMode != PreferenceMatchMode.Excluded ? "not " : string.Empty)}{string.Join(", ", criterion.Values)}";

    public static string DescribeMode(PreferenceMatchMode mode) => mode switch
    {
        PreferenceMatchMode.MustHave => "Must have",
        PreferenceMatchMode.Preferred => "Preferred",
        PreferenceMatchMode.Acceptable => "Acceptable",
        PreferenceMatchMode.Excluded => "Excluded",
        _ => "For reference only",
    };

    private static string DescribeRange(PreferenceCriterion criterion) =>
        (criterion.Minimum, criterion.Maximum) switch
        {
            ({ } minimum, { } maximum) => $"{Unit(criterion)}{minimum:0.##}–{maximum:0.##}",
            ({ } minimum, null) => $"at least {Unit(criterion)}{minimum:0.##}",
            (null, { } maximum) => $"at most {Unit(criterion)}{maximum:0.##}",
            _ => string.Empty,
        };

    private static string Unit(PreferenceCriterion criterion) => criterion.Unit is { } unit && unit != "CM" ? $"{unit} " : string.Empty;
}
