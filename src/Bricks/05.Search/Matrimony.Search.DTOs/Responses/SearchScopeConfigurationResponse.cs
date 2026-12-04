namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchScopeConfigurationResponse(string Scope, Guid? ScopeId, int Revision, IReadOnlyList<SearchFieldResponse> Fields, IReadOnlyList<SearchFieldOverrideResponse> Overrides);
