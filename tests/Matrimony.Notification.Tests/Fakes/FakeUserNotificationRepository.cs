using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeUserNotificationRepository : IUserNotificationRepository
{
    public List<UserNotification> Notifications { get; } = [];

    public void Add(UserNotification notification) => Notifications.Add(notification);

    public Task<UserNotification?> FindForRecipientAsync(Guid recipientUserId, Guid notificationId, CancellationToken cancellationToken) =>
        Task.FromResult(Notifications.FirstOrDefault(item => item.Id == notificationId && item.RecipientUserId == recipientUserId && item.IsInApp));

    public Task<IReadOnlyList<UserNotification>> ListForRecipientAsync(Guid recipientUserId, NotificationCategory? category, NotificationCursor? before, int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<UserNotification>>(Notifications
            .Where(item => item.RecipientUserId == recipientUserId && item.IsInApp && item.DismissedOn is null && (category is null || item.Category == category))
            .Where(item => before is null || item.LastOccurredOn < before.LastOccurredOn || (item.LastOccurredOn == before.LastOccurredOn && item.Id.CompareTo(before.NotificationId) < 0))
            .OrderByDescending(item => item.LastOccurredOn).ThenByDescending(item => item.Id).Take(take).ToList());

    public Task<IReadOnlyList<UserNotification>> ListUnreadAsync(Guid recipientUserId, NotificationCategory? category, DateTimeOffset upTo, int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<UserNotification>>(Notifications
            .Where(item => item.RecipientUserId == recipientUserId && item.IsInApp && item.ReadOn is null && item.LastOccurredOn <= upTo && (category is null || item.Category == category)).OrderBy(item => item.LastOccurredOn).Take(take).ToList());

    public Task<int> CountUnreadAsync(Guid recipientUserId, CancellationToken cancellationToken) =>
        Task.FromResult(Notifications.Count(item => item.RecipientUserId == recipientUserId && item.IsInApp && item.ReadOn is null && item.DismissedOn is null));

    public Task<UserNotification?> FindOpenGroupAsync(Guid recipientUserId, string typeCode, string groupKey, CancellationToken cancellationToken) =>
        Task.FromResult(Notifications.LastOrDefault(item => item.RecipientUserId == recipientUserId && item.TypeCode == typeCode && item.GroupKey == groupKey
            && item.IsInApp && item.ReadOn is null && item.DismissedOn is null));

    public Task<int> CountExternalSendsSinceAsync(Guid recipientUserId, string typeCode, string? groupKey, DateTimeOffset since, CancellationToken cancellationToken) =>
        Task.FromResult(Notifications
            .Where(item => item.RecipientUserId == recipientUserId && item.TypeCode == typeCode && (groupKey is null || item.GroupKey == groupKey))
            .SelectMany(item => item.Deliveries)
            .Where(delivery => delivery.Channel != DeliveryChannel.InApp)
            .Where(delivery => delivery.Status == NotificationDeliveryStatus.Queued || (delivery.Status == NotificationDeliveryStatus.Submitted && delivery.LastAttemptOn > since))
            .Select(delivery => (delivery.NotificationId, delivery.Occurrence)).Distinct().Count());

    public Task<IReadOnlyDictionary<UserNotificationStatus, int>> CountByStatusAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<UserNotificationStatus, int>>(Notifications.GroupBy(item => item.Status).ToDictionary(group => group.Key, group => group.Count()));

    public Task<int> CountDismissedAsync(CancellationToken cancellationToken) =>
        Task.FromResult(Notifications.Count(item => item.DismissedOn is not null));
}
