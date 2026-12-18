using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class NotificationLifecycle
{
    private static readonly HashSet<NotificationDeliveryStatus> Successful = [NotificationDeliveryStatus.Submitted, NotificationDeliveryStatus.Delivered];

    public static UserNotificationStatus Aggregate(UserNotificationStatus current, IReadOnlyCollection<NotificationDeliveryStatus> deliveries)
    {
        var considered = deliveries.Where(status => status != NotificationDeliveryStatus.Suppressed).ToList();
        return considered.Count == 0 ? UserNotificationStatus.Suppressed
            : considered.Contains(NotificationDeliveryStatus.Queued) ? WhileQueued(current)
            : considered.All(Successful.Contains) ? UserNotificationStatus.Sent
            : considered.All(status => status == NotificationDeliveryStatus.Failed) ? UserNotificationStatus.Failed
            : UserNotificationStatus.PartiallySent;
    }

    public static bool IsFinal(UserNotificationStatus status) =>
        status is not (UserNotificationStatus.Pending or UserNotificationStatus.Processing);

    private static UserNotificationStatus WhileQueued(UserNotificationStatus current) =>
        current == UserNotificationStatus.Pending ? UserNotificationStatus.Pending : UserNotificationStatus.Processing;
}
