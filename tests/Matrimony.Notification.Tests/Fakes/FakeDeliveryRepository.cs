using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeDeliveryRepository(FakeUserNotificationRepository notifications) : INotificationDeliveryRepository
{
    public Guid? UnreadableNotificationId { get; set; }

    public Task<IReadOnlyList<Guid>> ListNotificationIdsWithDueDeliveriesAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(notifications.Notifications
            .Where(notification => notification.Deliveries.Any(delivery => DeliveryAttemptRules.IsLeasable(delivery.Status, delivery.NextAttemptOn, delivery.LeaseExpiresOn, now)))
            .Select(notification => notification.Id).Take(take).ToList());

    public Task<UserNotification?> FindWithDeliveriesAsync(Guid notificationId, CancellationToken cancellationToken) =>
        notificationId == UnreadableNotificationId
            ? throw new InvalidOperationException("the notification cannot be read")
            : Task.FromResult(notifications.Notifications.FirstOrDefault(notification => notification.Id == notificationId));
}
