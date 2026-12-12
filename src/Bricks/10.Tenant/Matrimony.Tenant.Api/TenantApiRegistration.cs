using Matrimony.Endpoints.Controllers;
using Matrimony.Tenant.BusinessLogicServices;
using Matrimony.Tenant.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Tenant.Api;

public static class TenantApiRegistration
{
    public static IServiceCollection AddTenantApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddTenantBusinessLogic()
            .AddTenantOutboxDispatch()
            .AddTenantInfrastructure(configuration)
            .AddBrickControllers(typeof(TenantApiRegistration).Assembly);
}
