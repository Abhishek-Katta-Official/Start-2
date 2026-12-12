namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchResultResponse(Guid SearchRequestId, string Mode, string Status, int TotalCount, int Page, int PageSize, int TotalPages, string Sort, IReadOnlyList<SearchCandidateResponse> Results, IReadOnlyList<SearchFilterResponse> AppliedFilters, IReadOnlyList<string> IgnoredCriteria, int? PreferenceVersionNumber, bool IsCompatibilityAvailable, string ConfigurationVersion, DateTimeOffset ExecutedOn, int DurationMs, bool IsContactedExcluded = false);
