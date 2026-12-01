using Matrimony.Matching.BusinessLogicServices;
using Matrimony.Matching.Infrastructure;
using Matrimony.Matching.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matching.Mcp;

public static class MatchingMcpRegistration
{
    public static IServiceCollection AddMatchingMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddMatchingBusinessLogic()
            .AddMatchingInfrastructure(configuration);

    public static IMcpServerBuilder AddMatchingTools(this IMcpServerBuilder builder) =>
        builder.WithTools<MatchingTools>().WithTools<RecommendationTools>();
}
