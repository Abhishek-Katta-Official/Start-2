namespace Matrimony.Identity.DTOs.Responses;

public sealed record UserPageResponse(IReadOnlyList<UserSummaryResponse> Items, int TotalCount, int Page, int PageSize);
