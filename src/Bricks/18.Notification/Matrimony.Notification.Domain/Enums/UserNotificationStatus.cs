namespace Matrimony.Notification.Domain.Enums;

public enum UserNotificationStatus
{
    Pending,
    Processing,
    Sent,
    PartiallySent,
    Failed,
    Suppressed,
    Cancelled,
}
