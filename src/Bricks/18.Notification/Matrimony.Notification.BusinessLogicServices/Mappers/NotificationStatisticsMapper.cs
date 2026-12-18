using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.DTOs.Responses;
using Matrimony.Notification.Models.ValueObjects;

namespace Matrimony.Notification.BusinessLogicServices.Mappers;

public static class NotificationStatisticsMapper
{
    public static NotificationStatistics MapToStatistics(this IReadOnlyDictionary<UserNotificationStatus, int> counts, int dismissedCount) =>
        new(
            counts.Values.Sum(),
            dismissedCount,
            counts.GetValueOrDefault(UserNotificationStatus.Pending) + counts.GetValueOrDefault(UserNotificationStatus.Processing),
            counts.GetValueOrDefault(UserNotificationStatus.Sent) + counts.GetValueOrDefault(UserNotificationStatus.PartiallySent),
            counts.GetValueOrDefault(UserNotificationStatus.Failed));

    public static NotificationStatisticsResponse MapToResponse(this NotificationStatistics statistics) =>
        new(statistics.TotalCount, statistics.TotalCount - statistics.DismissedCount, statistics.DismissedCount, statistics.PendingCount, statistics.SentCount, statistics.FailedCount);
}
