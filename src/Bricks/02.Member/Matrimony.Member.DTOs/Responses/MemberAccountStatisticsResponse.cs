namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberAccountStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
