using Matrimony.Notification.Domain.Entities;

namespace Matrimony.Notification.Domain.Repositories;

public interface INotificationDeliveryRepository
{
    Task<IReadOnlyList<Guid>> ListNotificationIdsWithDueDeliveriesAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);

    Task<UserNotification?> FindWithDeliveriesAsync(Guid notificationId, CancellationToken cancellationToken);
}
