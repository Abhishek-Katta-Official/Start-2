using Matrimony.Integrations.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Matrimony.Integrations.Messaging;

public sealed class InProcessEventBus(IServiceScopeFactory scopes, IntegrationEventHandlerDirectory directory, ILogger<InProcessEventBus> logger)
    : IEventBus
{
    public async Task PublishAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        IntegrationEventSerializer.EnsureWithinLimit(integrationEvent);
        var subscribers = await directory.ListSubscribersAsync(integrationEvent.EventType);
        var failed = await DeliverToEachAsync(integrationEvent, subscribers, cancellationToken);
        if (failed.Count > 0) throw new IntegrationEventDeliveryException(integrationEvent.EventType, integrationEvent.EventId, failed);
    }

    private async Task<IReadOnlyList<string>> DeliverToEachAsync(IntegrationEvent integrationEvent, IReadOnlyList<IntegrationEventSubscriber> subscribers, CancellationToken cancellationToken)
    {
        var failed = new List<string>();
        if (subscribers.Count == 0) logger.LogDebug("Integration event {EventType} {EventId} has no subscriber", integrationEvent.EventType, integrationEvent.EventId);
        foreach (var subscriber in subscribers)
        {
            if (!await TryDeliverAsync(integrationEvent, subscriber, cancellationToken)) failed.Add(subscriber.SubscriberName);
        }
        return failed;
    }

    private async Task<bool> TryDeliverAsync(IntegrationEvent integrationEvent, IntegrationEventSubscriber subscriber, CancellationToken cancellationToken)
    {
        try
        {
            await DeliverAsync(integrationEvent, subscriber, cancellationToken);
            return true;
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "Subscriber {SubscriberName} failed to handle integration event {EventType} {EventId}", subscriber.SubscriberName, integrationEvent.EventType, integrationEvent.EventId);
            return false;
        }
    }

    private async Task DeliverAsync(IntegrationEvent integrationEvent, IntegrationEventSubscriber subscriber, CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        await IntegrationEventHandlerDirectory.Resolve(scope.ServiceProvider, subscriber).HandleAsync(integrationEvent, cancellationToken);
    }
}
