using Matrimony.Notification.BusinessLogicServices.Interfaces;
using Matrimony.Notification.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Notification.BusinessLogicServices;

public static class NotificationBusinessLogicRegistration
{
    public static IServiceCollection AddNotificationBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<INotificationMessageService, NotificationMessageService>();
}
