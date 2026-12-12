namespace Matrimony.Search.DTOs.Requests;

public sealed record SavedSearchRequest(string Name, string? Description = null, string? Mode = null, IReadOnlyList<SearchFilterRequest>? Filters = null, string? Sort = null, string? AlertFrequency = null, bool? IncludeUnknown = null, bool? ExcludeContacted = null);
