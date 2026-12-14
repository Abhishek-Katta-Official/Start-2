namespace Matrimony.Integrations.Abstractions.Messaging;

public interface IIntegrationEventHandler
{
    string EventType { get; }

    string SubscriberName { get; }

    Task HandleAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken);
}
