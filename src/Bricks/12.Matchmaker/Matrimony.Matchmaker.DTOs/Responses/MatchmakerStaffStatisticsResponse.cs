namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerStaffStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
