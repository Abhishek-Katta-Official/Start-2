namespace Matrimony.SharedKernel.Subscriptions;

public sealed record SubscriptionEventEnvelope(Guid EventId, string EventType, Guid SubscriptionId, Guid OwnerUserId, string PlanCode, string Status, DateTimeOffset OccurredOn);
