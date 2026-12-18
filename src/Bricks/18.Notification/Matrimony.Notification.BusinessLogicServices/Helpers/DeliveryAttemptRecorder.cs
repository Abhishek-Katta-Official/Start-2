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

public sealed class DeliveryAttemptRecorder(INotificationOutboxRepository outbox, IJitterSource jitter, IOptions<NotificationOptions> options, TimeProvider timeProvider, ILogger<DeliveryAttemptRecorder> logger)
{
    public void Record(UserNotification notification, NotificationDelivery delivery, DeliveryAttemptResult result)
    {
        var now = timeProvider.GetUtcNow();
        delivery.RecordAttempt(result, now, RetrySchedule.NextDelay(options.Value.Retry.MapToPolicy(), delivery.AttemptCount + 1, jitter.NextFraction()));
        notification.RefreshStatus(now);
        if (delivery.Status == NotificationDeliveryStatus.Failed) outbox.Add(NotificationOutboxMessage.Create(NotificationEventTypes.NotificationDeliveryFailed, notification, notification.MapToDeliveryFailedPayload(delivery), now));
        logger.LogInformation("Notification {NotificationNumber} {Channel} attempt {Attempt} is {Status} {FailureCode}", notification.NotificationNumber, delivery.Channel, delivery.AttemptCount, delivery.Status, delivery.FailureCode);
    }
}
