using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Tenancy;
using Matrimony.Tenant.BusinessLogicServices.Helpers;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Tenant.BusinessLogicServices;

public static class TenantBusinessLogicRegistration
{
    public static IServiceCollection AddTenantBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services.AddTenantHelpers().AddTenantServices();
    }

    public static IServiceCollection AddTenantOutboxDispatch(this IServiceCollection services) =>
        services.AddHostedService<TenantOutboxSchedule>();

    private static IServiceCollection AddTenantServices(this IServiceCollection services) =>
        services
            .AddScoped<IBureauTenantService, BureauTenantService>()
            .AddScoped<ITenantAdministrationService, TenantAdministrationService>()
            .AddScoped<ITenantLifecycleService, TenantLifecycleService>()
            .AddScoped<ITenantProvisioningService, TenantProvisioningService>()
            .AddScoped<ITenantMembershipService, TenantMembershipService>()
            .AddScoped<TenantDirectory>()
            .AddScoped<ITenantDirectory>(provider => provider.GetRequiredService<TenantDirectory>())
            .AddScoped<ITenantStatusReader>(provider => provider.GetRequiredService<TenantDirectory>())
            .AddScoped<ITenantContextResolver, TenantContextResolver>()
            .AddScoped<TenantOutboxDispatcher>();

    private static IServiceCollection AddTenantHelpers(this IServiceCollection services) =>
        services
            .AddScoped<TenantAccessGuard>().AddScoped<TenantChangeCommitter>().AddScoped<TenantOwnerReader>().AddScoped<TenantDetailsReader>()
            .AddScoped<TenantStatusRecorder>().AddScoped<TenantLifecycleChanger>().AddScoped<TenantDetailsUpdater>().AddScoped<InvitationIssuer>()
            .AddScoped<InvitationWorkflow>().AddScoped<InvitationAcceptor>().AddScoped<ProvisioningStepExecutor>().AddScoped<ProvisioningRunner>()
            .AddScoped<TenantCreator>();
}
