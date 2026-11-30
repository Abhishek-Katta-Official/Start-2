using Matrimony.Notification.BusinessLogicServices;
using Matrimony.Notification.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Notification.Api;

public static class NotificationApiRegistration
{
    public static IServiceCollection AddNotificationApi(this IServiceCollection services) =>
        services
            .AddNotificationBusinessLogic()
            .AddNotificationInfrastructure();
}
