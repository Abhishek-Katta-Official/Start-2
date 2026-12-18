using Matrimony.Endpoints.Controllers;
using Matrimony.Notification.BusinessLogicServices;
using Matrimony.Notification.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Notification.Api;

public static class NotificationApiRegistration
{
    public static IServiceCollection AddNotificationApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddNotificationBusinessLogic()
            .AddNotificationSchedule()
            .AddNotificationInfrastructure(configuration)
            .AddBrickControllers(typeof(NotificationApiRegistration).Assembly);
}
