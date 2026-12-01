namespace Matrimony.Integrations.Abstractions.Notifications;

public interface INotificationChannel
{
    NotificationChannelKind Kind { get; }

    Task<NotificationReceipt> SendAsync(NotificationMessage message, CancellationToken cancellationToken);
}
