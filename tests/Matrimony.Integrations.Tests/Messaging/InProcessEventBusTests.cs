using Matrimony.Integrations.Messaging;
using Microsoft.Extensions.Logging;

namespace Matrimony.Integrations.Tests.Messaging;

public sealed class InProcessEventBusTests
{
    [Fact]
    public async Task Delivers_once_to_every_handler_of_the_type_and_to_no_other()
    {
        var fixture = new EventBusFixture().WithHandler(EventBusFixture.RequestedType, "first").WithHandler(EventBusFixture.RequestedType, "second").WithHandler("chat.message_sent.v1", "other");

        await fixture.Build().PublishAsync(EventBusFixture.Event(), CancellationToken.None);

        Assert.Equal(["first", "second"], fixture.Journal.Entries.Select(entry => entry.SubscriberName));
    }

    [Fact]
    public async Task Runs_each_handler_in_its_own_scope()
    {
        var fixture = new EventBusFixture().WithHandler(EventBusFixture.RequestedType, "first").WithHandler(EventBusFixture.RequestedType, "second");

        await fixture.Build().PublishAsync(EventBusFixture.Event(), CancellationToken.None);

        Assert.Equal(2, fixture.Journal.Entries.Select(entry => entry.ScopeMarker).Distinct().Count());
    }

    [Fact]
    public async Task Keeps_delivering_after_a_failure_and_names_the_failed_subscriber()
    {
        var fixture = new EventBusFixture().WithHandler(EventBusFixture.RequestedType, "broken", fails: true).WithHandler(EventBusFixture.RequestedType, "healthy");

        var failure = await Assert.ThrowsAsync<IntegrationEventDeliveryException>(() => fixture.Build().PublishAsync(EventBusFixture.Event(), CancellationToken.None));

        Assert.Equal(["broken"], failure.FailedSubscribers);
        Assert.Contains(fixture.Journal.Entries, entry => entry.SubscriberName == "healthy");
        Assert.Contains(fixture.Logger.Entries, entry => entry.Level == LogLevel.Error && entry.Message.Contains("broken"));
    }

    [Fact]
    public async Task Completes_and_logs_at_debug_when_nobody_subscribes()
    {
        var fixture = new EventBusFixture();

        await fixture.Build().PublishAsync(EventBusFixture.Event(), CancellationToken.None);

        Assert.Contains(fixture.Logger.Entries, entry => entry.Level == LogLevel.Debug && entry.Message.Contains(EventBusFixture.RequestedType));
    }

    [Fact]
    public async Task Refuses_a_payload_over_64_kilobytes_before_any_handler_runs()
    {
        var fixture = new EventBusFixture().WithHandler(EventBusFixture.RequestedType, "first");
        var oversized = EventBusFixture.Event(payloadJson: $"\"{new string('x', IntegrationEventSerializer.MaximumPayloadBytes)}\"");

        await Assert.ThrowsAsync<ArgumentException>(() => fixture.Build().PublishAsync(oversized, CancellationToken.None));

        Assert.Empty(fixture.Journal.Entries);
    }
}
