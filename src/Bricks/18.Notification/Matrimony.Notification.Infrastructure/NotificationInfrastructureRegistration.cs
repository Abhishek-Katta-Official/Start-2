using Matrimony.Notification.Domain.Repositories;
using Matrimony.Notification.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Notification.Infrastructure;

public static class NotificationInfrastructureRegistration
{
    public static IServiceCollection AddNotificationInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<INotificationMessageRepository, InMemoryNotificationMessageRepository>();
}
