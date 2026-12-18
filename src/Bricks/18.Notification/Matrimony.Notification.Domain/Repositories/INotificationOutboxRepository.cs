using Matrimony.Notification.Domain.Entities;

namespace Matrimony.Notification.Domain.Repositories;

public interface INotificationOutboxRepository
{
    void Add(NotificationOutboxMessage message);

    Task<IReadOnlyList<NotificationOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
