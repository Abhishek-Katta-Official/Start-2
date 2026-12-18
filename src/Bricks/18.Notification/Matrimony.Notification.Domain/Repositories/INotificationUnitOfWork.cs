namespace Matrimony.Notification.Domain.Repositories;

public interface INotificationUnitOfWork
{
    Task<NotificationSaveResult> SaveChangesAsync(CancellationToken cancellationToken);
}
