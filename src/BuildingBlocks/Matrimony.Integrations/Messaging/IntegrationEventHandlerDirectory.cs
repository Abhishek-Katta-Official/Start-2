using Matrimony.Integrations.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Integrations.Messaging;

public sealed class IntegrationEventHandlerDirectory(IServiceScopeFactory scopes)
{
    public async Task<IReadOnlyList<IntegrationEventSubscriber>> ListSubscribersAsync(string eventType)
    {
        await using var scope = scopes.CreateAsyncScope();
        return ListHandlers(scope.ServiceProvider)
            .Select((handler, position) => (handler, position))
            .Where(entry => string.Equals(entry.handler.EventType, eventType, StringComparison.Ordinal))
            .Select(entry => new IntegrationEventSubscriber(entry.position, entry.handler.SubscriberName))
            .ToList();
    }

    public static IIntegrationEventHandler Resolve(IServiceProvider services, IntegrationEventSubscriber subscriber) =>
        ListHandlers(services).ElementAt(subscriber.Position);

    private static IEnumerable<IIntegrationEventHandler> ListHandlers(IServiceProvider services) =>
        services.GetServices<IIntegrationEventHandler>();
}
