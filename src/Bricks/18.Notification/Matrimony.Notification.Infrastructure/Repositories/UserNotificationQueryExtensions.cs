using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Infrastructure.Repositories;

public static class UserNotificationQueryExtensions
{
    public static IQueryable<UserNotification> FilterBefore(this IQueryable<UserNotification> notifications, NotificationCursor? before) =>
        before is null
            ? notifications
            : notifications.Where(notification => notification.LastOccurredOn < before.LastOccurredOn
                || (notification.LastOccurredOn == before.LastOccurredOn && notification.Id.CompareTo(before.NotificationId) < 0));
}
