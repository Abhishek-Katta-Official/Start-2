namespace Matrimony.Matching.DTOs.Responses;

public sealed record MatchCandidateStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
