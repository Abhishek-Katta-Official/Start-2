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
        return services.AddNotificationHelpers().AddNotificationServices();
    }

    public static IServiceCollection AddNotificationSchedule(this IServiceCollection services) =>
        services.AddHostedService<NotificationSchedule>();

    private static IServiceCollection AddNotificationServices(this IServiceCollection services) =>
        services
            .AddScoped<INotificationStatisticsService, NotificationStatisticsService>()
            .AddScoped<INotificationRequestPublisher, BusNotificationRequestPublisher>()
            .AddScoped<IIntegrationEventHandler, NotificationRequestedHandler>()
            .AddScoped<NotificationOutboxDispatcher>();

    private static IServiceCollection AddNotificationHelpers(this IServiceCollection services) =>
        services
            .AddScoped<EnabledChannelReader>().AddScoped<NotificationIntake>().AddScoped<NotificationRecorder>()
            .AddScoped<NotificationBuilder>().AddScoped<NotificationContentComposer>().AddScoped<NotificationCommitter>().AddScoped<NotificationWorkScheduler>();
}
