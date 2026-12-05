namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistItemsResponse(
    ShortlistSummaryResponse Shortlist,
    IReadOnlyList<ShortlistItemResponse> Items,
    int Limit,
    bool HasPaidPlan,
    int TotalCount,
    int Page,
    int PageSize);
