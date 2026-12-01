using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.BusinessLogicServices.Services;
using Matrimony.SharedKernel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Subscription.BusinessLogicServices;

public static class SubscriptionBusinessLogicRegistration
{
    public static IServiceCollection AddSubscriptionBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services
            .AddScoped<IPlanSubscriptionService, PlanSubscriptionService>()
            .AddScoped<IFeatureGate, SubscriptionFeatureGate>()
            .AddScoped<IMembershipTierReader, SubscriptionMembershipTierReader>();
    }
}
