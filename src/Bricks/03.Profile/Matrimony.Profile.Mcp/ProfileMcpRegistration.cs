using Matrimony.Profile.BusinessLogicServices;
using Matrimony.Profile.Infrastructure;
using Matrimony.Profile.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Profile.Mcp;

public static class ProfileMcpRegistration
{
    public static IServiceCollection AddProfileMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddProfileBusinessLogic()
            .AddProfileInfrastructure(configuration);

    public static IMcpServerBuilder AddProfileTools(this IMcpServerBuilder builder) =>
        builder.WithTools<ProfileTools>().WithTools<PhotoRequestTools>();
}
