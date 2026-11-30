using Matrimony.PrivacySafety.BusinessLogicServices;
using Matrimony.PrivacySafety.Infrastructure;
using Matrimony.PrivacySafety.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.PrivacySafety.Mcp;

public static class PrivacySafetyMcpRegistration
{
    public static IServiceCollection AddPrivacySafetyMcp(this IServiceCollection services) =>
        services
            .AddPrivacySafetyBusinessLogic()
            .AddPrivacySafetyInfrastructure();

    public static IMcpServerBuilder AddPrivacySafetyTools(this IMcpServerBuilder builder) =>
        builder.WithTools<PrivacySafetyTools>();
}
