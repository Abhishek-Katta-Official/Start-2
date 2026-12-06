using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Payments;
using Matrimony.SharedKernel.Subscriptions;
using Matrimony.Subscription.BusinessLogicServices.Helpers;
using Matrimony.Subscription.BusinessLogicServices.Interfaces;
using Matrimony.Subscription.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Subscription.BusinessLogicServices;

public static class SubscriptionBusinessLogicRegistration
{
    public static IServiceCollection AddSubscriptionBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services.AddSubscriptionHelpers().AddSubscriptionServices();
    }

    public static IServiceCollection AddSubscriptionSchedule(this IServiceCollection services) =>
        services.AddHostedService<SubscriptionSchedule>();

    private static IServiceCollection AddSubscriptionServices(this IServiceCollection services) =>
        services
            .AddScoped<IPlanSubscriptionService, PlanSubscriptionService>()
            .AddScoped<IPlanCatalogueService, PlanCatalogueService>()
            .AddScoped<IEntitlementReader, EntitlementReader>()
            .AddScoped<IFeatureGate, SubscriptionFeatureGate>()
            .AddScoped<IMembershipTierReader, SubscriptionMembershipTierReader>()
            .AddScoped<IPaymentEventSubscriber, SubscriptionPaymentSubscriber>()
            .AddScoped<SubscriptionOutboxDispatcher>()
            .AddScoped<SubscriptionExpiryRunner>();

    private static IServiceCollection AddSubscriptionHelpers(this IServiceCollection services) =>
        services
            .AddScoped<SubscriptionRecorder>().AddScoped<SubscriptionCommitter>().AddScoped<BureauPlacementGuard>().AddScoped<SubscriptionOpener>()
            .AddScoped<SubscriptionActivator>().AddScoped<CheckoutStarter>().AddScoped<SubscriptionCanceller>();
}
