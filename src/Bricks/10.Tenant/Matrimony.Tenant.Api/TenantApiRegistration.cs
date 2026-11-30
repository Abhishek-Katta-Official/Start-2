using Matrimony.Tenant.BusinessLogicServices;
using Matrimony.Tenant.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Tenant.Api;

public static class TenantApiRegistration
{
    public static IServiceCollection AddTenantApi(this IServiceCollection services) =>
        services
            .AddTenantBusinessLogic()
            .AddTenantInfrastructure();
}
