using Matrimony.Notification.BusinessLogicServices;
using Matrimony.Notification.Infrastructure;
using Matrimony.Notification.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Notification.Mcp;

public static class NotificationMcpRegistration
{
    public static IServiceCollection AddNotificationMcp(this IServiceCollection services) =>
        services
            .AddNotificationBusinessLogic()
            .AddNotificationInfrastructure();

    public static IMcpServerBuilder AddNotificationTools(this IMcpServerBuilder builder) =>
        builder.WithTools<NotificationTools>();
}
