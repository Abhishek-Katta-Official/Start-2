namespace Matrimony.Integrations.Abstractions.Notifications;

public interface INotificationDispatcher
{
    Task<NotificationReceipt> DispatchAsync(NotificationMessage message, CancellationToken cancellationToken);
}
