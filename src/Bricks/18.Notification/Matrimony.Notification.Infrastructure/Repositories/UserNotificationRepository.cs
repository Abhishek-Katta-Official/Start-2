using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class UserNotificationRepository(NotificationDbContext context) : IUserNotificationRepository
{
    public void Add(UserNotification notification) => context.UserNotifications.Add(notification);

    public Task<UserNotification?> FindForRecipientAsync(Guid recipientUserId, Guid notificationId, CancellationToken cancellationToken) =>
        FilterByRecipient(recipientUserId, null).FirstOrDefaultAsync(notification => notification.Id == notificationId, cancellationToken);

    public async Task<IReadOnlyList<UserNotification>> ListForRecipientAsync(Guid recipientUserId, NotificationCategory? category, NotificationCursor? before, int take, CancellationToken cancellationToken) =>
        await FilterByRecipient(recipientUserId, category)
            .AsNoTracking()
            .Where(notification => notification.DismissedOn == null)
            .FilterBefore(before)
            .OrderByDescending(notification => notification.LastOccurredOn)
            .ThenByDescending(notification => notification.Id)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UserNotification>> ListUnreadAsync(Guid recipientUserId, NotificationCategory? category, DateTimeOffset upTo, int take, CancellationToken cancellationToken) =>
        await FilterByRecipient(recipientUserId, category)
            .Where(notification => notification.ReadOn == null && notification.DismissedOn == null && notification.LastOccurredOn <= upTo)
            .OrderBy(notification => notification.LastOccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);

    public Task<int> CountUnreadAsync(Guid recipientUserId, CancellationToken cancellationToken) =>
        FilterByRecipient(recipientUserId, null).CountAsync(notification => notification.ReadOn == null && notification.DismissedOn == null, cancellationToken);

    public Task<UserNotification?> FindOpenGroupAsync(Guid recipientUserId, string typeCode, string groupKey, CancellationToken cancellationToken) =>
        context.UserNotifications
            .Include(notification => notification.Deliveries.Where(delivery => delivery.Status != NotificationDeliveryStatus.Suppressed))
            .Where(notification => notification.RecipientUserId == recipientUserId && notification.TypeCode == typeCode && notification.GroupKey == groupKey)
            .Where(notification => notification.IsInApp && notification.ReadOn == null && notification.DismissedOn == null)
            .OrderByDescending(notification => notification.LastOccurredOn)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<int> CountExternalSendsSinceAsync(Guid recipientUserId, string typeCode, string? groupKey, DateTimeOffset since, CancellationToken cancellationToken) =>
        context.UserNotifications
            .Where(notification => notification.RecipientUserId == recipientUserId && notification.TypeCode == typeCode && (groupKey == null || notification.GroupKey == groupKey))
            .SelectMany(notification => notification.Deliveries)
            .Where(delivery => delivery.Channel != DeliveryChannel.InApp)
            .Where(delivery => delivery.Status == NotificationDeliveryStatus.Queued
                || ((delivery.Status == NotificationDeliveryStatus.Submitted || delivery.Status == NotificationDeliveryStatus.Delivered) && delivery.LastAttemptOn > since))
            .Select(delivery => new { delivery.NotificationId, delivery.Occurrence })
            .Distinct()
            .CountAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<UserNotificationStatus, int>> CountByStatusAsync(CancellationToken cancellationToken) =>
        await context.UserNotifications
            .GroupBy(notification => notification.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() })
            .ToDictionaryAsync(group => group.Status, group => group.Count, cancellationToken);

    public Task<int> CountDismissedAsync(CancellationToken cancellationToken) =>
        context.UserNotifications.CountAsync(notification => notification.DismissedOn != null, cancellationToken);

    private IQueryable<UserNotification> FilterByRecipient(Guid recipientUserId, NotificationCategory? category) =>
        context.UserNotifications.Where(notification => notification.RecipientUserId == recipientUserId && notification.IsInApp && (category == null || notification.Category == category));
}
