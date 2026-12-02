using Matrimony.Preferences.Domain.Enums;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceOperatorRules
{
    private static readonly PreferenceMatchMode[] AllModes = Enum.GetValues<PreferenceMatchMode>();

    public static IReadOnlyList<PreferenceOperator> ListOperators(PreferenceDataType type) => type switch
    {
        PreferenceDataType.Integer or PreferenceDataType.Decimal or PreferenceDataType.Date => [PreferenceOperator.Between, PreferenceOperator.GreaterThan, PreferenceOperator.LessThan],
        PreferenceDataType.Lookup => [PreferenceOperator.In, PreferenceOperator.NotIn, PreferenceOperator.Equals, PreferenceOperator.NotEquals],
        PreferenceDataType.MultiLookup => [PreferenceOperator.In, PreferenceOperator.NotIn],
        PreferenceDataType.Boolean => [PreferenceOperator.Equals],
        PreferenceDataType.Geo => [PreferenceOperator.WithinRadius],
        _ => [PreferenceOperator.Contains],
    };

    public static IReadOnlyList<PreferenceMatchMode> ListModes(PreferenceDataType type) => type switch
    {
        PreferenceDataType.Text => [PreferenceMatchMode.Informational],
        PreferenceDataType.Boolean => [PreferenceMatchMode.MustHave, PreferenceMatchMode.Preferred, PreferenceMatchMode.Informational],
        _ => AllModes,
    };

    public static bool UsesRange(PreferenceOperator value) =>
        value is PreferenceOperator.Between or PreferenceOperator.GreaterThan or PreferenceOperator.LessThan or PreferenceOperator.WithinRadius;

    public static bool UsesValues(PreferenceOperator value) => !UsesRange(value) || value == PreferenceOperator.WithinRadius;

    public static bool NeedsMinimum(PreferenceOperator value) => value is PreferenceOperator.Between or PreferenceOperator.GreaterThan;

    public static bool NeedsMaximum(PreferenceOperator value) => value is PreferenceOperator.Between or PreferenceOperator.LessThan or PreferenceOperator.WithinRadius;

    public static bool TakesSingleValue(PreferenceOperator value) => value is PreferenceOperator.Equals or PreferenceOperator.NotEquals or PreferenceOperator.WithinRadius;
}
