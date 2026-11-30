using Matrimony.Verification.BusinessLogicServices;
using Matrimony.Verification.Infrastructure;
using Matrimony.Verification.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Verification.Mcp;

public static class VerificationMcpRegistration
{
    public static IServiceCollection AddVerificationMcp(this IServiceCollection services) =>
        services
            .AddVerificationBusinessLogic()
            .AddVerificationInfrastructure();

    public static IMcpServerBuilder AddVerificationTools(this IMcpServerBuilder builder) =>
        builder.WithTools<VerificationTools>();
}
