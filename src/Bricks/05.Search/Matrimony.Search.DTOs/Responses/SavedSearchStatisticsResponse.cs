namespace Matrimony.Search.DTOs.Responses;

public sealed record SavedSearchStatisticsResponse(int TotalCount, int ActiveCount, int PausedCount, int ArchivedCount, int WithAlertsCount);
