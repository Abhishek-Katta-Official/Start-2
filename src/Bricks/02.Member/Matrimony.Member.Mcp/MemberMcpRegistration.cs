using Matrimony.Member.BusinessLogicServices;
using Matrimony.Member.Infrastructure;
using Matrimony.Member.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Member.Mcp;

public static class MemberMcpRegistration
{
    public static IServiceCollection AddMemberMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddMemberBusinessLogic()
            .AddMemberInfrastructure(configuration);

    public static IMcpServerBuilder AddMemberTools(this IMcpServerBuilder builder) =>
        builder.WithTools<MemberTools>();
}
