namespace Matrimony.Profile.DTOs.Responses;

public sealed record ProfileSearchResponse(IReadOnlyList<ProfileCardResponse> Items, int TotalCount, int Page, int PageSize);
