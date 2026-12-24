using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Repositories;

public interface IUserNotificationRepository
{
    void Add(UserNotification notification);

    Task<UserNotification?> FindOpenGroupAsync(Guid recipientUserId, string typeCode, string groupKey, CancellationToken cancellationToken);

    Task<int> CountExternalSendsSinceAsync(Guid recipientUserId, string typeCode, string? groupKey, DateTimeOffset since, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<UserNotificationStatus, int>> CountByStatusAsync(CancellationToken cancellationToken);

    Task<int> CountDismissedAsync(CancellationToken cancellationToken);
}
