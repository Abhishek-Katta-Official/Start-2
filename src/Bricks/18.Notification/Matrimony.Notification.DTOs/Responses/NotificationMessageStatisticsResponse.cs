namespace Matrimony.Notification.DTOs.Responses;

public sealed record NotificationMessageStatisticsResponse(int TotalCount, int ActiveCount, int ArchivedCount);
