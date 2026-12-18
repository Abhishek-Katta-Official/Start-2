using Matrimony.Integrations.Abstractions.Messaging;

namespace Matrimony.Integrations.Tests.Messaging;

public sealed class RecordingHandler(string eventType, string subscriberName, HandlerJournal journal, ScopedMarker marker, bool fails = false)
    : IIntegrationEventHandler
{
    public string EventType => eventType;

    public string SubscriberName => subscriberName;

    public Task HandleAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        journal.Record(new HandledEvent(subscriberName, integrationEvent.EventId, marker.Id));
        return fails ? throw new InvalidOperationException($"{subscriberName} failed") : Task.CompletedTask;
    }
}
