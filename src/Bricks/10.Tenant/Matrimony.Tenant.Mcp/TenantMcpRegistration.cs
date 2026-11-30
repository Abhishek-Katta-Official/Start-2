using Matrimony.Tenant.BusinessLogicServices;
using Matrimony.Tenant.Infrastructure;
using Matrimony.Tenant.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Tenant.Mcp;

public static class TenantMcpRegistration
{
    public static IServiceCollection AddTenantMcp(this IServiceCollection services) =>
        services
            .AddTenantBusinessLogic()
            .AddTenantInfrastructure();

    public static IMcpServerBuilder AddTenantTools(this IMcpServerBuilder builder) =>
        builder.WithTools<TenantTools>();
}
