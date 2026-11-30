using Matrimony.Shortlist.BusinessLogicServices;
using Matrimony.Shortlist.Infrastructure;
using Matrimony.Shortlist.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Shortlist.Mcp;

public static class ShortlistMcpRegistration
{
    public static IServiceCollection AddShortlistMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddShortlistBusinessLogic()
            .AddShortlistInfrastructure(configuration);

    public static IMcpServerBuilder AddShortlistTools(this IMcpServerBuilder builder) =>
        builder.WithTools<ShortlistTools>();
}
