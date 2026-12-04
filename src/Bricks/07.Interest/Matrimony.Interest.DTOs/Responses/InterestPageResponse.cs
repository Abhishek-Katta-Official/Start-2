namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestPageResponse(IReadOnlyList<InterestResponse> Items, int TotalCount, int Page, int PageSize);
