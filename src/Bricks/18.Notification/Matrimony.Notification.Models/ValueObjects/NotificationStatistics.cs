namespace Matrimony.Notification.Models.ValueObjects;

public sealed record NotificationStatistics(int TotalCount, int DismissedCount, int PendingCount, int SentCount, int FailedCount);
