using Matrimony.Integrations.Abstractions.Messaging;
using Matrimony.Integrations.Messaging;
using Matrimony.Integrations.Registration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Integrations.Tests.Registration;

public sealed class ProviderSelectionTests
{
    [Fact]
    public void Registers_the_in_process_bus_by_default()
    {
        var services = new ServiceCollection().AddLogging().AddIntegrationSockets(IntegrationSettings.With());

        Assert.IsType<InProcessEventBus>(services.BuildServiceProvider().GetRequiredService<IEventBus>());
    }

    [Fact]
    public void Fails_at_startup_for_an_unknown_event_bus()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddIntegrationSockets(IntegrationSettings.With(("EventBus", "Kafka"))));

        Assert.Contains("Integrations:EventBus", failure.Message);
    }
}
