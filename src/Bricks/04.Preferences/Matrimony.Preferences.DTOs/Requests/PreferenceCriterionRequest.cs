namespace Matrimony.Preferences.DTOs.Requests;

public sealed record PreferenceCriterionRequest(
    Guid? Id,
    string FieldCode,
    string? MatchMode,
    string? Operator,
    IReadOnlyList<string>? Values,
    decimal? Minimum,
    decimal? Maximum,
    string? Unit,
    decimal? Weight,
    int? Priority,
    bool? IsEnabled,
    bool? IsNegotiable,
    bool? IsNoPreference,
    string? Notes);
