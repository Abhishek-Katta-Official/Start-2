namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistEntryStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
