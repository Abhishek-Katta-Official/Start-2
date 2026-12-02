namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceCriterionResponse(
    Guid Id,
    string FieldCode,
    string Label,
    string Section,
    string MatchMode,
    string Operator,
    IReadOnlyList<string> Values,
    decimal? Minimum,
    decimal? Maximum,
    string? Unit,
    decimal? Weight,
    int Priority,
    bool IsEnabled,
    bool IsNegotiable,
    bool IsNoPreference,
    string? Notes,
    string Summary,
    bool IsSensitive,
    bool IsRedacted);
