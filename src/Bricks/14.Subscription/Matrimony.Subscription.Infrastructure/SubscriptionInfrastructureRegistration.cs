using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Subscription.Infrastructure;

public static class SubscriptionInfrastructureRegistration
{
    public static IServiceCollection AddSubscriptionInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IPlanSubscriptionRepository, InMemoryPlanSubscriptionRepository>();
}
