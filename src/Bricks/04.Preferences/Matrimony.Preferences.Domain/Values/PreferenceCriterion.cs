using Matrimony.Preferences.Domain.Enums;

namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceCriterion(
    Guid Id,
    string FieldCode,
    PreferenceMatchMode MatchMode,
    PreferenceOperator Operator,
    IReadOnlyList<string> Values,
    decimal? Minimum,
    decimal? Maximum,
    string? Unit,
    decimal? Weight,
    int Priority,
    bool IsEnabled,
    bool IsNegotiable,
    bool IsNoPreference,
    string? Notes)
{
    public const int DefaultPriority = 50;

    public bool IsInclusive => MatchMode is PreferenceMatchMode.MustHave or PreferenceMatchMode.Preferred or PreferenceMatchMode.Acceptable
        && Operator is not (PreferenceOperator.NotIn or PreferenceOperator.NotEquals);

    public bool IsExclusion => IsUsable && (MatchMode == PreferenceMatchMode.Excluded || Operator is PreferenceOperator.NotIn or PreferenceOperator.NotEquals);

    public bool IsUsable => IsEnabled && !IsNoPreference && MatchMode != PreferenceMatchMode.Informational;

    public bool IsHardCondition => IsUsable && (MatchMode == PreferenceMatchMode.MustHave || IsExclusion);

    public bool IsScored => MatchMode is PreferenceMatchMode.Preferred or PreferenceMatchMode.Acceptable;

    public bool IsAnswered => IsEnabled && (IsNoPreference || Values.Count > 0 || Minimum is not null || Maximum is not null);
}
