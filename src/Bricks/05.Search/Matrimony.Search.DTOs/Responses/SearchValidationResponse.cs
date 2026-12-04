namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchValidationResponse(bool IsValid, IReadOnlyList<SearchIssueResponse> Issues, IReadOnlyList<SearchFilterResponse> AppliedFilters);
