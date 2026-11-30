using Matrimony.Interest.BusinessLogicServices;
using Matrimony.Interest.Infrastructure;
using Matrimony.Interest.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Interest.Mcp;

public static class InterestMcpRegistration
{
    public static IServiceCollection AddInterestMcp(this IServiceCollection services) =>
        services
            .AddInterestBusinessLogic()
            .AddInterestInfrastructure();

    public static IMcpServerBuilder AddInterestTools(this IMcpServerBuilder builder) =>
        builder.WithTools<InterestTools>();
}
