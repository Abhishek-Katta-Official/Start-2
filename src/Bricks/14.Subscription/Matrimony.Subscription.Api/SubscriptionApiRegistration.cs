using Matrimony.Subscription.BusinessLogicServices;
using Matrimony.Subscription.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Subscription.Api;

public static class SubscriptionApiRegistration
{
    public static IServiceCollection AddSubscriptionApi(this IServiceCollection services) =>
        services
            .AddSubscriptionBusinessLogic()
            .AddSubscriptionInfrastructure();
}
