namespace Matrimony.Search.DTOs.Requests;

public sealed record ReplaceSearchFieldOverridesRequest(IReadOnlyList<SearchFieldOverrideRequest> Overrides);
