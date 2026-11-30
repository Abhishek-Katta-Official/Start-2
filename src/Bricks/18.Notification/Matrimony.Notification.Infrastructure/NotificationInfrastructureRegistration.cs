using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Persistence;
using Matrimony.Notification.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Notification.Infrastructure;

public static class NotificationInfrastructureRegistration
{
    public static IServiceCollection AddNotificationInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<NotificationDbContext>(configuration, NotificationDbContext.SchemaName)
            .AddScoped<INotificationMessageRepository, NotificationMessageRepository>();
}
