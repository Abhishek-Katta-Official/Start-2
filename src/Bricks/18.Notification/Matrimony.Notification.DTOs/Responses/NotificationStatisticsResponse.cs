namespace Matrimony.Notification.DTOs.Responses;

public sealed record NotificationStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount, int PendingCount, int SentCount, int FailedCount);
