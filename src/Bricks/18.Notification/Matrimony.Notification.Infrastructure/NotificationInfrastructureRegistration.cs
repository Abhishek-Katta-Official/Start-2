using Matrimony.DataLayer;
using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Matrimony.Notification.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Notification.Infrastructure;

public static class NotificationInfrastructureRegistration
{
    public static IServiceCollection AddNotificationInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<NotificationDbContext>(configuration, NotificationDbContext.SchemaName)
            .AddScoped<IUserNotificationRepository, UserNotificationRepository>()
            .AddScoped<INotificationInboxRepository, NotificationInboxRepository>()
            .AddScoped<INotificationOutboxRepository, NotificationOutboxRepository>()
            .AddScoped<INotificationNumberSequence, NotificationNumberSequence>()
            .AddScoped<INotificationTemplateRepository, NotificationTemplateRepository>()
            .AddScoped<INotificationPreferenceRepository, NotificationPreferenceRepository>()
            .AddScoped<INotificationDeliveryRepository, NotificationDeliveryRepository>()
            .AddScoped<INotificationRetentionRepository, NotificationRetentionRepository>()
            .AddScoped<INotificationUnitOfWork, NotificationUnitOfWork>();
}
