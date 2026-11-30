using Matrimony.Profile.BusinessLogicServices;
using Matrimony.Profile.Infrastructure;
using Matrimony.Profile.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Profile.Mcp;

public static class ProfileMcpRegistration
{
    public static IServiceCollection AddProfileMcp(this IServiceCollection services) =>
        services
            .AddProfileBusinessLogic()
            .AddProfileInfrastructure();

    public static IMcpServerBuilder AddProfileTools(this IMcpServerBuilder builder) =>
        builder.WithTools<ProfileTools>();
}
