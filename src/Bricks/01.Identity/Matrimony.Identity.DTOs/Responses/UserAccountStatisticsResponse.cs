namespace Matrimony.Identity.DTOs.Responses;

public sealed record UserAccountStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
