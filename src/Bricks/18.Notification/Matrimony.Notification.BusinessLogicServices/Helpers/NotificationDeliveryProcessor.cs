using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationDeliveryProcessor(DeliveryLeaseClaimer claimer, DeliveryAttempter attempter, DeliveryAttemptRecorder recorder)
{
    public async Task ProcessAsync(Guid notificationId, CancellationToken cancellationToken)
    {
        if (await claimer.ClaimAsync(notificationId, cancellationToken) is not { } claimed) return;
        var outcomes = new List<DeliveryOutcome>();
        foreach (var delivery in claimed.Deliveries) outcomes.Add(await attempter.AttemptAsync(claimed.Notification, delivery, cancellationToken));
        await recorder.RecordAsync(notificationId, outcomes, cancellationToken);
    }
}
