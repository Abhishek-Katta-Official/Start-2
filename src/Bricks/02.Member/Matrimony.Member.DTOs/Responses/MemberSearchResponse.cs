namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberSearchResponse(IReadOnlyList<MemberListItemResponse> Items, int TotalCount, int Page, int PageSize);
