namespace Matrimony.Preferences.DTOs.Requests;

public sealed record PreferenceFieldOverrideRequest(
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
    IReadOnlyList<string>? Modes,
    IReadOnlyList<string>? Operators,
    string? DefaultMode,
    decimal? MinValue,
    decimal? MaxValue);
