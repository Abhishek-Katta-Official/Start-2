using Matrimony.Integrations.Abstractions.Caching;
using Matrimony.Integrations.Abstractions.Jobs;
using Matrimony.Integrations.Abstractions.Messaging;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Integrations.Abstractions.Payments;
using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.Integrations.Abstractions.Scanning;
using Matrimony.Integrations.Abstractions.Storage;
using Matrimony.Integrations.Abstractions.Verification;
using Matrimony.Integrations.Caching;
using Matrimony.Integrations.Jobs;
using Matrimony.Integrations.Messaging;
using Matrimony.Integrations.Notifications;
using Matrimony.Integrations.Options;
using Matrimony.Integrations.PaymentPlugin.Registration;
using Matrimony.Integrations.Payments;
using Matrimony.Integrations.Realtime;
using Matrimony.Integrations.Scanning;
using Matrimony.Integrations.Storage;
using Matrimony.Integrations.Verification;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Matrimony.Integrations.Registration;

public static class IntegrationRegistration
{
    public static IServiceCollection AddIntegrationSockets(this IServiceCollection services, IConfiguration configuration)
    {
        var options = IntegrationOptionsReader.Read(configuration);
        services.Configure<IntegrationOptions>(configuration.GetSection(IntegrationOptions.SectionName));
        return services
            .AddPaymentSocket(options, configuration)
            .AddNotificationSockets(options)
            .AddInfrastructureSockets(options)
            .AddScanningSocket(options)
            .AddMessagingSocket(options)
            .AddRealtimeSocket(options);
    }

    private static IServiceCollection AddRealtimeSocket(this IServiceCollection services, IntegrationOptions options)
    {
        ProviderSelection.Require("Realtime", options.Realtime, IntegrationProviders.SignalR, IntegrationProviders.None);
        ProviderSelection.Require("RealtimeBackplane", options.RealtimeBackplane, IntegrationProviders.None, IntegrationProviders.Redis);
        services.TryAddSingleton<IRealtimePublisher, NullRealtimePublisher>();
        return services;
    }

    private static IServiceCollection AddScanningSocket(this IServiceCollection services, IntegrationOptions options)
    {
        ProviderSelection.Require("MalwareScanning", options.MalwareScanning, IntegrationProviders.TestSignature);
        services.TryAddSingleton<IMalwareScanner, TestSignatureMalwareScanner>();
        return services;
    }

    private static IServiceCollection AddMessagingSocket(this IServiceCollection services, IntegrationOptions options)
    {
        ProviderSelection.Require("EventBus", options.EventBus, IntegrationProviders.InProcess);
        services.TryAddSingleton<IntegrationEventHandlerDirectory>();
        services.TryAddSingleton<IEventBus, InProcessEventBus>();
        return services;
    }

    private static IServiceCollection AddPaymentSocket(this IServiceCollection services, IntegrationOptions options, IConfiguration configuration)
    {
        ProviderSelection.Require("Payment", options.Payment, IntegrationProviders.Simulated, IntegrationProviders.PaymentPlugin);
        if (ProviderSelection.IsSelected(options.Payment, IntegrationProviders.PaymentPlugin)) services.AddPaymentPluginGateway(configuration);
        services.TryAddSingleton<IPaymentGateway, SimulatedPaymentGateway>();
        return services;
    }

    private static IServiceCollection AddNotificationSockets(this IServiceCollection services, IntegrationOptions options)
    {
        ProviderSelection.Require("Notifications", options.Notifications, IntegrationProviders.Log);
        foreach (var kind in Enum.GetValues<NotificationChannelKind>())
        {
            services.AddSingleton<INotificationChannel>(provider => new LoggingNotificationChannel(kind, provider.GetRequiredService<ILogger<LoggingNotificationChannel>>()));
        }
        services.TryAddSingleton<INotificationDispatcher, NotificationDispatcher>();
        services.TryAddSingleton<IOtpDelivery, SmsOtpDelivery>();
        return services;
    }

    private static IServiceCollection AddInfrastructureSockets(this IServiceCollection services, IntegrationOptions options)
    {
        ProviderSelection.Require("FileStorage", options.FileStorage, IntegrationProviders.LocalDisk);
        ProviderSelection.Require("IdentityVerification", options.IdentityVerification, IntegrationProviders.ManualReview);
        ProviderSelection.Require("Cache", options.Cache, IntegrationProviders.Memory);
        ProviderSelection.Require("BackgroundJobs", options.BackgroundJobs, IntegrationProviders.InProcess);
        services.AddMemoryCache().TryAddSingleton<IFileStorage, LocalDiskFileStorage>();
        return services.AddDevelopmentServiceSockets();
    }

    private static IServiceCollection AddDevelopmentServiceSockets(this IServiceCollection services)
    {
        services.TryAddSingleton<IIdentityDocumentVerifier, ManualReviewDocumentVerifier>();
        services.TryAddSingleton<ICacheStore, MemoryCacheStore>();
        services.TryAddSingleton<IBackgroundJobScheduler, InProcessBackgroundJobScheduler>();
        return services;
    }
}
