using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Domain.Repositories;

public interface IUserNotificationRepository
{
    void Add(UserNotification notification);

    Task<UserNotification?> FindForRecipientAsync(Guid recipientUserId, Guid notificationId, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserNotification>> ListForRecipientAsync(Guid recipientUserId, NotificationCategory? category, NotificationCursor? before, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<UserNotification>> ListUnreadAsync(Guid recipientUserId, NotificationCategory? category, DateTimeOffset upTo, int take, CancellationToken cancellationToken);

    Task<int> CountUnreadAsync(Guid recipientUserId, CancellationToken cancellationToken);

    Task<UserNotification?> FindOpenGroupAsync(Guid recipientUserId, string typeCode, string groupKey, CancellationToken cancellationToken);

    Task<int> CountExternalSendsSinceAsync(Guid recipientUserId, string typeCode, string? groupKey, DateTimeOffset since, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<UserNotificationStatus, int>> CountByStatusAsync(CancellationToken cancellationToken);

    Task<int> CountDismissedAsync(CancellationToken cancellationToken);
}
