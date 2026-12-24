namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class NotificationDeliveryProcessor(DeliveryLeaseClaimer claimer, DeliveryAttempter attempter, DeliveryAttemptRecorder recorder, NotificationAttemptCommitter committer)
{
    public async Task ProcessAsync(Guid notificationId, CancellationToken cancellationToken)
    {
        if (await claimer.ClaimAsync(notificationId, cancellationToken) is not { } claimed) return;
        foreach (var delivery in claimed.Deliveries) recorder.Record(claimed.Notification, delivery, await attempter.AttemptAsync(claimed.Notification, delivery, cancellationToken));
        await committer.TrySaveAsync(cancellationToken);
    }
}
