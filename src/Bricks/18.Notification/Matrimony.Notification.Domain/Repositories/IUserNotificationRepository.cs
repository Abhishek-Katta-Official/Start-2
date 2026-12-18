using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Repositories;

public interface IUserNotificationRepository
{
    void Add(UserNotification notification);

    Task<IReadOnlyDictionary<UserNotificationStatus, int>> CountByStatusAsync(CancellationToken cancellationToken);

    Task<int> CountDismissedAsync(CancellationToken cancellationToken);
}
