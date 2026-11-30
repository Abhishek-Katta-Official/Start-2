using Matrimony.Interest.BusinessLogicServices;
using Matrimony.Interest.Infrastructure;
using Matrimony.Interest.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Interest.Mcp;

public static class InterestMcpRegistration
{
    public static IServiceCollection AddInterestMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddInterestBusinessLogic()
            .AddInterestInfrastructure(configuration);

    public static IMcpServerBuilder AddInterestTools(this IMcpServerBuilder builder) =>
        builder.WithTools<InterestTools>();
}
