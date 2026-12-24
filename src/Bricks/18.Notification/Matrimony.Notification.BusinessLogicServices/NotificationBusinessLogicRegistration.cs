using Matrimony.Integrations.Abstractions.Messaging;
using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.BusinessLogicServices.Options;
using Matrimony.Notification.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Notifications;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Notification.BusinessLogicServices;

public static class NotificationBusinessLogicRegistration
{
    public static IServiceCollection AddNotificationBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddOptions<NotificationOptions>().BindConfiguration(NotificationOptions.SectionName);
        return services.AddSingleton<IJitterSource, SharedRandomJitterSource>().AddNotificationIntake().AddNotificationDelivery().AddNotificationPreferences().AddNotificationServices();
    }

    public static IServiceCollection AddNotificationSchedule(this IServiceCollection services) =>
        services.AddHostedService<NotificationSchedule>();

    private static IServiceCollection AddNotificationServices(this IServiceCollection services) =>
        services
            .AddScoped<INotificationStatisticsService, NotificationStatisticsService>()
            .AddScoped<INotificationPreferenceService, NotificationPreferenceService>()
            .AddScoped<INotificationCentreService, NotificationCentreService>()
            .AddScoped<NotificationReadMarker>()
            .AddScoped<INotificationReadMarker>(provider => provider.GetRequiredService<NotificationReadMarker>())
            .AddScoped<NotificationRealtimeRelay>()
            .AddScoped<INotificationRequestPublisher, BusNotificationRequestPublisher>()
            .AddScoped<IIntegrationEventHandler, NotificationRequestedHandler>()
            .AddScoped<NotificationOutboxDispatcher>()
            .AddScoped<NotificationDeliveryWorker>()
            .AddScoped<NotificationRetentionJob>();

    private static IServiceCollection AddNotificationIntake(this IServiceCollection services) =>
        services
            .AddScoped<EnabledChannelReader>().AddScoped<IntakeContextReader>().AddScoped<NotificationIntake>().AddScoped<NotificationRecorder>()
            .AddScoped<DeliveryPlanner>().AddScoped<NotificationBuilder>().AddScoped<NotificationContentComposer>().AddScoped<NotificationCommitter>().AddScoped<NotificationWorkScheduler>();

    private static IServiceCollection AddNotificationPreferences(this IServiceCollection services) =>
        services
            .AddScoped<RecipientPreferenceReader>().AddScoped<PreferenceChoiceWriter>().AddScoped<PreferenceChanger>().AddScoped<PreferenceCommitter>();

    private static IServiceCollection AddNotificationDelivery(this IServiceCollection services) =>
        services
            .AddScoped<ConsentGate>().AddScoped<DeliveryGate>().AddScoped<DeliveryAttempter>()
            .AddScoped<DeliverySender>().AddScoped<DeliveryAttemptRecorder>().AddScoped<NotificationAttemptCommitter>()
            .AddScoped<DeliveryLeaseClaimer>().AddScoped<NotificationDeliveryProcessor>();
}
