using Matrimony.Admin.BusinessLogicServices;
using Matrimony.Admin.Infrastructure;
using Matrimony.Admin.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Admin.Mcp;

public static class AdminMcpRegistration
{
    public static IServiceCollection AddAdminMcp(this IServiceCollection services) =>
        services
            .AddAdminBusinessLogic()
            .AddAdminInfrastructure();

    public static IMcpServerBuilder AddAdminTools(this IMcpServerBuilder builder) =>
        builder.WithTools<AdminTools>();
}
