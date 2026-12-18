using Matrimony.Integrations.Abstractions.Messaging;
using Matrimony.Integrations.Messaging;
using Matrimony.Integrations.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Matrimony.Integrations.Tests.Messaging;

public sealed class EventBusFixture
{
    public const string RequestedType = "notification.requested.v1";

    public HandlerJournal Journal { get; } = new();

    public CapturingLogger<InProcessEventBus> Logger { get; } = new();

    public EventBusFixture WithHandler(string eventType, string subscriberName, bool fails = false)
    {
        handlers.Add((eventType, subscriberName, fails));
        return this;
    }

    public IEventBus Build()
    {
        var services = new ServiceCollection().AddSingleton(Journal).AddScoped<ScopedMarker>().AddSingleton<IntegrationEventHandlerDirectory>();
        handlers.ForEach(handler => services.AddScoped<IIntegrationEventHandler>(provider => new RecordingHandler(handler.EventType, handler.SubscriberName, Journal, provider.GetRequiredService<ScopedMarker>(), handler.Fails)));
        services.AddSingleton<ILogger<InProcessEventBus>>(Logger).AddSingleton<IEventBus, InProcessEventBus>();
        return services.BuildServiceProvider().GetRequiredService<IEventBus>();
    }

    public static IntegrationEvent Event(string eventType = RequestedType, string payloadJson = "{}") =>
        new(Guid.CreateVersion7(), eventType, 1, "interest", DateTimeOffset.UtcNow, null, null, payloadJson);

    private readonly List<(string EventType, string SubscriberName, bool Fails)> handlers = [];
}
