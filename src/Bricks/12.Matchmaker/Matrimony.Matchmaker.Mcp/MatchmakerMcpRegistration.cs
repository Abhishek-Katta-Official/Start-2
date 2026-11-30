using Matrimony.Matchmaker.BusinessLogicServices;
using Matrimony.Matchmaker.Infrastructure;
using Matrimony.Matchmaker.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matchmaker.Mcp;

public static class MatchmakerMcpRegistration
{
    public static IServiceCollection AddMatchmakerMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddMatchmakerBusinessLogic()
            .AddMatchmakerInfrastructure(configuration);

    public static IMcpServerBuilder AddMatchmakerTools(this IMcpServerBuilder builder) =>
        builder.WithTools<MatchmakerTools>();
}
