namespace Matrimony.Integrations.Abstractions.Messaging;

public interface IEventBus
{
    Task PublishAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken);
}
