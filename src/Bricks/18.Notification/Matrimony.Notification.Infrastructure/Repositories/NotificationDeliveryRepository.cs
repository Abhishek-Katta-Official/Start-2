using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Repositories;

public sealed class NotificationDeliveryRepository(NotificationDbContext context) : INotificationDeliveryRepository
{
    public async Task<IReadOnlyList<Guid>> ListNotificationIdsWithDueDeliveriesAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await context.NotificationDeliveries
            .AsNoTracking()
            .Where(delivery => delivery.Status == NotificationDeliveryStatus.Queued
                && (delivery.NextAttemptOn == null || delivery.NextAttemptOn <= now)
                && (delivery.LeaseExpiresOn == null || delivery.LeaseExpiresOn <= now))
            .GroupBy(delivery => delivery.NotificationId)
            .OrderBy(group => group.Min(delivery => delivery.NextAttemptOn))
            .Select(group => group.Key)
            .Take(take)
            .ToListAsync(cancellationToken);

    public Task<UserNotification?> FindWithDeliveriesAsync(Guid notificationId, CancellationToken cancellationToken) =>
        context.UserNotifications.Include(notification => notification.Deliveries).FirstOrDefaultAsync(notification => notification.Id == notificationId, cancellationToken);
}
