using Matrimony.SharedKernel.Directory;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Tenant.BusinessLogicServices;

public static class TenantBusinessLogicRegistration
{
    public static IServiceCollection AddTenantBusinessLogic(this IServiceCollection services) =>
        services
            .AddScoped<IBureauTenantService, BureauTenantService>()
            .AddScoped<ITenantDirectory, TenantDirectory>();
}
