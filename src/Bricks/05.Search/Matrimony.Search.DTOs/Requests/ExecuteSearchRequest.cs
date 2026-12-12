namespace Matrimony.Search.DTOs.Requests;

public sealed record ExecuteSearchRequest(string? Mode = null, IReadOnlyList<SearchFilterRequest>? Filters = null, string? Sort = null, int? Page = null, int? PageSize = null, bool? IncludeUnknown = null, bool? ExcludeContacted = null);
