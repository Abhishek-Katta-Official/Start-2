using Matrimony.Subscription.BusinessLogicServices;
using Matrimony.Subscription.Infrastructure;
using Matrimony.Subscription.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Subscription.Mcp;

public static class SubscriptionMcpRegistration
{
    public static IServiceCollection AddSubscriptionMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddSubscriptionBusinessLogic()
            .AddSubscriptionInfrastructure(configuration);

    public static IMcpServerBuilder AddSubscriptionTools(this IMcpServerBuilder builder) =>
        builder.WithTools<SubscriptionTools>();
}
