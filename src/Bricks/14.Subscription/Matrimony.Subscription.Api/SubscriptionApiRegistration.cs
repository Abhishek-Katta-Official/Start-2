using Matrimony.Endpoints.Controllers;
using Matrimony.Subscription.BusinessLogicServices;
using Matrimony.Subscription.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Subscription.Api;

public static class SubscriptionApiRegistration
{
    public static IServiceCollection AddSubscriptionApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddSubscriptionBusinessLogic()
            .AddSubscriptionSchedule()
            .AddSubscriptionInfrastructure(configuration)
            .AddBrickControllers(typeof(SubscriptionApiRegistration).Assembly);
}
