namespace Matrimony.Notification.Domain.Rules;

public sealed record DeliveryOutcome(Guid DeliveryId, DeliveryDecision Decision, DeliveryAttemptResult? Result);
