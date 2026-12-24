using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.BusinessLogicServices.Mappers;
using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.Domain.Entities;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Domain.Rules;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public sealed class DeliveryAttemptRecorder(INotificationDeliveryRepository deliveries, NotificationAttemptCommitter committer, INotificationOutboxRepository outbox, IJitterSource jitter, IOptions<NotificationOptions> options, TimeProvider timeProvider, ILogger<DeliveryAttemptRecorder> logger)
{
    public async Task RecordAsync(Guid notificationId, IReadOnlyList<DeliveryOutcome> outcomes, CancellationToken cancellationToken)
    {
        foreach (var _ in Enumerable.Range(0, ConcurrencyRetry.MaximumAttempts))
        {
            if (await TryRecordAsync(notificationId, outcomes, cancellationToken)) return;
        }

        logger.LogWarning("Notification {NotificationId} kept changing, so its {Count} send results were not saved", notificationId, outcomes.Count);
    }

    private async Task<bool> TryRecordAsync(Guid notificationId, IReadOnlyList<DeliveryOutcome> outcomes, CancellationToken cancellationToken)
    {
        if (await deliveries.FindWithDeliveriesAsync(notificationId, cancellationToken) is not { } notification) return true;
        foreach (var outcome in outcomes) RecordWhileLeased(notification, notification.Deliveries.Single(delivery => delivery.Id == outcome.DeliveryId), outcome);
        return await committer.TrySaveAsync(cancellationToken);
    }

    private void RecordWhileLeased(UserNotification notification, NotificationDelivery delivery, DeliveryOutcome outcome)
    {
        if (delivery.HoldsLease(outcome.LeaseExpiresOn)) Record(notification, delivery, outcome);
        else logger.LogWarning("Notification {NotificationNumber} {Channel} was claimed again before this send finished, so its result is ignored", notification.NotificationNumber, delivery.Channel);
    }

    private void Record(UserNotification notification, NotificationDelivery delivery, DeliveryOutcome outcome)
    {
        var now = timeProvider.GetUtcNow();
        Apply(delivery, outcome, now);
        notification.RefreshStatus(now);
        if (delivery.Status == NotificationDeliveryStatus.Failed) outbox.Add(NotificationOutboxMessage.Create(NotificationEventTypes.NotificationDeliveryFailed, notification, notification.MapToDeliveryFailedPayload(delivery), now));
        logger.LogInformation("Notification {NotificationNumber} {Channel} attempt {Attempt} is {Status} {FailureCode}", notification.NotificationNumber, delivery.Channel, delivery.AttemptCount, delivery.Status, delivery.FailureCode);
    }

    private void Apply(NotificationDelivery delivery, DeliveryOutcome outcome, DateTimeOffset now)
    {
        if (outcome.Decision.Verdict == DeliveryVerdict.Suppress) delivery.Suppress(outcome.Decision.ReasonCode!);
        else if (outcome.Decision.Verdict == DeliveryVerdict.Defer) delivery.Defer(outcome.Decision.NextAttemptOn!.Value);
        else delivery.RecordAttempt(outcome.Result!, now, RetrySchedule.NextDelay(options.Value.Retry.MapToPolicy(), delivery.AttemptCount + 1, jitter.NextFraction()));
    }
}
