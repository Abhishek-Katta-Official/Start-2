using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class DeliveryLeaseClaimer(INotificationDeliveryRepository deliveries, NotificationAttemptCommitter committer, IOptions<NotificationOptions> options, TimeProvider timeProvider)
{
    public async Task<ClaimedDeliveries?> ClaimAsync(Guid notificationId, CancellationToken cancellationToken)
    {
        if (await deliveries.FindWithDeliveriesAsync(notificationId, cancellationToken) is not { } notification) return null;
        var leased = notification.LeaseDueDeliveries(timeProvider.GetUtcNow(), TimeSpan.FromSeconds(options.Value.Retry.LeaseSeconds));
        return leased.Count > 0 && await committer.TrySaveAsync(cancellationToken) ? new ClaimedDeliveries(notification, leased) : null;
    }
}
