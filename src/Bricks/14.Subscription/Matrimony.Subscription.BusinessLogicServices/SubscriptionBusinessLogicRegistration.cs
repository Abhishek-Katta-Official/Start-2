using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Subscription.BusinessLogicServices;

public static class SubscriptionBusinessLogicRegistration
{
    public static IServiceCollection AddSubscriptionBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IPlanSubscriptionService, PlanSubscriptionService>();
}
