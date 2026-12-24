using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class DeliveryAttempter(DeliveryGate gate, DeliverySender sender)
{
    public async Task<DeliveryOutcome> AttemptAsync(UserNotification notification, NotificationDelivery delivery, CancellationToken cancellationToken)
    {
        var decision = await gate.DecideAsync(notification, delivery.Channel, cancellationToken);
        return new DeliveryOutcome(delivery.Id, decision, decision.Verdict == DeliveryVerdict.Send ? await sender.SendAsync(notification, delivery, cancellationToken) : null);
    }
}
