using Matrimony.Notification.Domain.Entities;

namespace Matrimony.Notification.Domain.Repositories;

public interface INotificationMessageRepository
{
    Task AddAsync(NotificationMessage entity, CancellationToken cancellationToken);

    Task<NotificationMessage?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<NotificationMessage>> ListAsync(CancellationToken cancellationToken);
}
