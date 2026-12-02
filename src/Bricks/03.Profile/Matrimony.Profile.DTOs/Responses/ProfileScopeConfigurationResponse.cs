namespace Matrimony.Profile.DTOs.Responses;

public sealed record ProfileScopeConfigurationResponse(
    string Scope,
    Guid? ScopeId,
    IReadOnlyList<ProfileFieldOverrideResponse> Overrides,
    IReadOnlyList<ProfileFieldResponse> Inherited,
    IReadOnlyList<ProfileFieldResponse> Effective,
    IReadOnlyDictionary<string, int> SectionWeights);
