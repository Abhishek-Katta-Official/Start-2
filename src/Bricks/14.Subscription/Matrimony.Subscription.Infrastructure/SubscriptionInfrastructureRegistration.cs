using Matrimony.DataLayer;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Infrastructure.Persistence;
using Matrimony.Subscription.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Subscription.Infrastructure;

public static class SubscriptionInfrastructureRegistration
{
    public static IServiceCollection AddSubscriptionInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<SubscriptionDbContext>(configuration, SubscriptionDbContext.SchemaName)
            .AddScoped<IPlanSubscriptionRepository, PlanSubscriptionRepository>()
            .AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>()
            .AddScoped<ISubscriptionOutboxRepository, SubscriptionOutboxRepository>()
            .AddScoped<ISubscriptionUnitOfWork, SubscriptionUnitOfWork>()
            .AddScoped<ISubscriptionNumberSequence, SubscriptionNumberSequence>();
}
