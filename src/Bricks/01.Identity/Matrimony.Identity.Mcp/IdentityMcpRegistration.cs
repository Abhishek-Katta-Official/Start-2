using Matrimony.Identity.BusinessLogicServices;
using Matrimony.Identity.Infrastructure;
using Matrimony.Identity.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Identity.Mcp;

public static class IdentityMcpRegistration
{
    public static IServiceCollection AddIdentityMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddIdentityBusinessLogic(configuration)
            .AddIdentityInfrastructure(configuration);

    public static IMcpServerBuilder AddIdentityTools(this IMcpServerBuilder builder) =>
        builder.WithTools<IdentityTools>();
}
