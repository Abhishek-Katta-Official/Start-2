using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class UserNotificationRepository(NotificationDbContext context) : IUserNotificationRepository
{
    public void Add(UserNotification notification) => context.UserNotifications.Add(notification);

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
}
