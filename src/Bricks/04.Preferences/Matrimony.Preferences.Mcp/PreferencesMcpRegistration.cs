using Matrimony.Preferences.BusinessLogicServices;
using Matrimony.Preferences.Infrastructure;
using Matrimony.Preferences.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Preferences.Mcp;

public static class PreferencesMcpRegistration
{
    public static IServiceCollection AddPreferencesMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddPreferencesBusinessLogic()
            .AddPreferencesInfrastructure(configuration);

    public static IMcpServerBuilder AddPreferencesTools(this IMcpServerBuilder builder) =>
        builder.WithTools<PreferencesTools>();
}
