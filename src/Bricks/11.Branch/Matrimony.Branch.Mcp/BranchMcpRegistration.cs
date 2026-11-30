using Matrimony.Branch.BusinessLogicServices;
using Matrimony.Branch.Infrastructure;
using Matrimony.Branch.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Branch.Mcp;

public static class BranchMcpRegistration
{
    public static IServiceCollection AddBranchMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBranchBusinessLogic()
            .AddBranchInfrastructure(configuration);

    public static IMcpServerBuilder AddBranchTools(this IMcpServerBuilder builder) =>
        builder.WithTools<BranchTools>();
}
