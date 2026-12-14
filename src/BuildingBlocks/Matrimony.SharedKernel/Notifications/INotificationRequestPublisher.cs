namespace Matrimony.SharedKernel.Notifications;

public interface INotificationRequestPublisher
{
    Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken);
}
