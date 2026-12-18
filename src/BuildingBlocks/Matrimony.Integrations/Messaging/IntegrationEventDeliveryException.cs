namespace Matrimony.Integrations.Messaging;

public sealed class IntegrationEventDeliveryException(string eventType, Guid eventId, IReadOnlyList<string> failedSubscribers)
    : Exception($"Integration event {eventType} {eventId} failed in {string.Join(", ", failedSubscribers)}.")
{
    public string EventType { get; } = eventType;

    public Guid EventId { get; } = eventId;

    public IReadOnlyList<string> FailedSubscribers { get; } = failedSubscribers;
}
