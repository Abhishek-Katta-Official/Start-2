using Matrimony.Admin.BusinessLogicServices;
using Matrimony.Admin.Infrastructure;
using Matrimony.Admin.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Admin.Mcp;

public static class AdminMcpRegistration
{
    public static IServiceCollection AddAdminMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddAdminBusinessLogic()
            .AddAdminInfrastructure(configuration);

    public static IMcpServerBuilder AddAdminTools(this IMcpServerBuilder builder) =>
        builder.WithTools<AdminTools>().WithTools<FieldChangeHistoryTools>();
}
