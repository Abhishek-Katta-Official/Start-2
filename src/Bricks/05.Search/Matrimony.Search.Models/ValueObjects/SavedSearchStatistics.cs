namespace Matrimony.Search.Models.ValueObjects;

public sealed record SavedSearchStatistics(int TotalCount, int ActiveCount, int PausedCount, int ArchivedCount, int WithAlertsCount);
