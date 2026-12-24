namespace Matrimony.Notification.Domain.Rules;

public sealed record DeliveryOutcome(Guid DeliveryId, DateTimeOffset? LeaseExpiresOn, DeliveryDecision Decision, DeliveryAttemptResult? Result);
