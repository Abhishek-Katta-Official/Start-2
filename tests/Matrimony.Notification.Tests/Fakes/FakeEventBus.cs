using Matrimony.Integrations.Abstractions.Messaging;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeEventBus : IEventBus
{
    public List<IntegrationEvent> Published { get; } = [];

    public Task PublishAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        Published.Add(integrationEvent);
        return Task.CompletedTask;
    }
}
