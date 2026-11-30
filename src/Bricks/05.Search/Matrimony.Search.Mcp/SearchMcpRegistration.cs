using Matrimony.Search.BusinessLogicServices;
using Matrimony.Search.Infrastructure;
using Matrimony.Search.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Search.Mcp;

public static class SearchMcpRegistration
{
    public static IServiceCollection AddSearchMcp(this IServiceCollection services) =>
        services
            .AddSearchBusinessLogic()
            .AddSearchInfrastructure();

    public static IMcpServerBuilder AddSearchTools(this IMcpServerBuilder builder) =>
        builder.WithTools<SearchTools>();
}
