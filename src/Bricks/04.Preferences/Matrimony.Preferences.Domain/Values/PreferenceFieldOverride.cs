using Matrimony.Preferences.Domain.Enums;

namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceFieldOverride(
    string FieldCode,
    string? Label,
    string? HelpText,
    string? Placeholder,
    int? DisplayOrder,
    bool? Visible,
    bool? Enabled,
    bool? Required,
    bool? Searchable,
    bool? Scorable,
    IReadOnlyList<PreferenceMatchMode>? Modes,
    IReadOnlyList<PreferenceOperator>? Operators,
    PreferenceMatchMode? DefaultMode,
    decimal? MinValue,
    decimal? MaxValue);
