namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PartnerPreferenceStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount, int DraftCount, int PausedCount, int ExpiredCount, int AverageCompletionPercent);
