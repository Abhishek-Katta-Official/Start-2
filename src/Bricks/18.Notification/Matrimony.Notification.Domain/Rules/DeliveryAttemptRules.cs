using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Domain.Rules;

public static class DeliveryAttemptRules
{
    public static DeliveryAttemptDecision Decide(DeliveryAttemptResult result, TimeSpan? retryDelay) =>
        result.IsAccepted ? new(NotificationDeliveryStatus.Submitted, null)
        : result.FailureKind == DeliveryFailureKind.Permanent ? new(NotificationDeliveryStatus.Failed, result.FailureCode ?? DeliveryFailureCodes.Rejected)
        : retryDelay is null ? new(NotificationDeliveryStatus.Failed, DeliveryFailureCodes.MaxAttempts)
        : new(NotificationDeliveryStatus.Queued, result.FailureCode ?? DeliveryFailureCodes.ProviderUnavailable);

    public static bool IsLeasable(NotificationDeliveryStatus status, DateTimeOffset? nextAttemptOn, DateTimeOffset? leaseExpiresOn, DateTimeOffset now) =>
        status == NotificationDeliveryStatus.Queued && (nextAttemptOn is null || nextAttemptOn <= now) && (leaseExpiresOn is null || leaseExpiresOn <= now);
}
