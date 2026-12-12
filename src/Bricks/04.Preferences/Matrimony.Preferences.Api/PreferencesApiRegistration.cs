using Matrimony.Endpoints.Controllers;
using Matrimony.Preferences.BusinessLogicServices;
using Matrimony.Preferences.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Preferences.Api;

public static class PreferencesApiRegistration
{
    public static IServiceCollection AddPreferencesApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddPreferencesBusinessLogic()
            .AddPreferenceSchedule()
            .AddPreferencesInfrastructure(configuration)
            .AddBrickControllers(typeof(PreferencesApiRegistration).Assembly);
}
