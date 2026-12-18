using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.Integrations.Realtime;
using Matrimony.Integrations.Registration;
using Matrimony.Integrations.SignalR.Publishing;
using Matrimony.Integrations.SignalR.Registration;
using Matrimony.Integrations.Tests.Registration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RealtimeRegistrationTests
{
    [Fact]
    public void Registers_the_signalr_publisher_by_default()
    {
        var configuration = IntegrationSettings.With();
        var services = new ServiceCollection().AddLogging().AddIntegrationSockets(configuration).AddRealtimeHub(configuration);

        Assert.IsType<SignalRRealtimePublisher>(services.BuildServiceProvider().GetRequiredService<IRealtimePublisher>());
    }

    [Fact]
    public void Registers_the_null_publisher_when_realtime_is_none()
    {
        var configuration = IntegrationSettings.With(("Realtime", "None"));
        var services = new ServiceCollection().AddLogging().AddIntegrationSockets(configuration).AddRealtimeHub(configuration);

        Assert.IsType<NullRealtimePublisher>(services.BuildServiceProvider().GetRequiredService<IRealtimePublisher>());
    }

    [Fact]
    public void Maps_no_hub_when_realtime_is_none()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["Integrations:Realtime"] = "None";
        var app = builder.Build();

        app.MapRealtimeHub();

        Assert.Empty(((IEndpointRouteBuilder)app).DataSources);
    }

    [Theory]
    [InlineData("Realtime", "Pusher")]
    [InlineData("RealtimeBackplane", "Kafka")]
    public void Fails_at_startup_for_an_unknown_realtime_provider(string socket, string provider)
    {
        var failure = Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddIntegrationSockets(IntegrationSettings.With((socket, provider))));

        Assert.Contains($"Integrations:{socket}", failure.Message);
    }

    [Fact]
    public void Fails_at_startup_when_the_redis_backplane_has_no_connection_string()
    {
        var configuration = IntegrationSettings.With(("RealtimeBackplane", "Redis"));

        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddRealtimeHub(configuration));
    }
}
