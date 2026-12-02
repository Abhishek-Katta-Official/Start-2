namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceScopeConfigurationResponse(
    string Scope,
    Guid? ScopeId,
    int Revision,
    IReadOnlyList<PreferenceFieldResponse> Inherited,
    IReadOnlyList<PreferenceFieldOverrideResponse> Overrides,
    IReadOnlyList<PreferenceFieldResponse> Effective,
    IReadOnlyList<PreferenceConfigurationRevisionResponse> Revisions);
