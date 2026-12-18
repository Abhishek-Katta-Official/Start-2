using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.Integrations.Options;
using Matrimony.Integrations.Registration;
using Matrimony.Integrations.SignalR.Authentication;
using Matrimony.Integrations.SignalR.Hubs;
using Matrimony.Integrations.SignalR.Publishing;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Matrimony.Integrations.SignalR.Registration;

public static class RealtimeRegistration
{
    public const string BackplaneChannelPrefix = "matrimony-realtime";

    public static IServiceCollection AddRealtimeHub(this IServiceCollection services, IConfiguration configuration)
    {
        var options = IntegrationOptionsReader.Read(configuration);
        if (!ProviderSelection.IsSelected(options.Realtime, IntegrationProviders.SignalR)) return services;
        services.AddSignalR(ConfigureHub).AddBackplane(options, configuration);
        services.Replace(ServiceDescriptor.Singleton<IRealtimePublisher, SignalRRealtimePublisher>());
        return services.AddSingleton<IPostConfigureOptions<JwtBearerOptions>, RealtimeJwtQueryTokenConfiguration>();
    }

    public static WebApplication MapRealtimeHub(this WebApplication app)
    {
        if (!ProviderSelection.IsSelected(IntegrationOptionsReader.Read(app.Configuration).Realtime, IntegrationProviders.SignalR)) return app;
        app.UseWebSockets(BuildWebSocketOptions(app.Configuration));
        app.MapHub<RealtimeHub>(RealtimeHubRoute.Path, ConfigureConnections).RequireAuthorization(AuthorizationPolicies.SignedIn);
        return app;
    }

    private static ISignalRServerBuilder AddBackplane(this ISignalRServerBuilder signalR, IntegrationOptions options, IConfiguration configuration) =>
        ProviderSelection.IsSelected(options.RealtimeBackplane, IntegrationProviders.Redis)
            ? signalR.AddStackExchangeRedis(ReadRedisConnection(configuration), redis => redis.Configuration.ChannelPrefix = RedisChannel.Literal(BackplaneChannelPrefix))
            : signalR;

    private static void ConfigureHub(HubOptions options)
    {
        options.KeepAliveInterval = TimeSpan.FromSeconds(15);
        options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
        options.MaximumReceiveMessageSize = RealtimeEnvelopeMapper.MaximumPayloadBytes;
        options.EnableDetailedErrors = false;
    }

    private static void ConfigureConnections(HttpConnectionDispatcherOptions options)
    {
        options.Transports = HttpTransportType.WebSockets;
        options.CloseOnAuthenticationExpiration = true;
    }

    private static Microsoft.AspNetCore.Builder.WebSocketOptions BuildWebSocketOptions(IConfiguration configuration)
    {
        var options = new Microsoft.AspNetCore.Builder.WebSocketOptions { KeepAliveInterval = TimeSpan.FromSeconds(15) };
        foreach (var origin in RealtimeOrigins.Read(configuration)) options.AllowedOrigins.Add(origin);
        return options;
    }

    private static string ReadRedisConnection(IConfiguration configuration) =>
        configuration.GetConnectionString("Redis") is { Length: > 0 } connection
            ? connection
            : throw new InvalidOperationException("Integrations:RealtimeBackplane is 'Redis', but ConnectionStrings:Redis is not set. Provide it through the environment or the secret store.");
}
