using Matrimony.Crm.BusinessLogicServices;
using Matrimony.Crm.Infrastructure;
using Matrimony.Crm.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Crm.Mcp;

public static class CrmMcpRegistration
{
    public static IServiceCollection AddCrmMcp(this IServiceCollection services) =>
        services
            .AddCrmBusinessLogic()
            .AddCrmInfrastructure();

    public static IMcpServerBuilder AddCrmTools(this IMcpServerBuilder builder) =>
        builder.WithTools<CrmTools>();
}
