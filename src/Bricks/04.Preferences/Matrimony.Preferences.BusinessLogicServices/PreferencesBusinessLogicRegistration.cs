using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Matching;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Preferences.BusinessLogicServices;

public static class PreferencesBusinessLogicRegistration
{
    public static IServiceCollection AddPreferencesBusinessLogic(this IServiceCollection services) =>
        services
            .AddScoped<IPartnerPreferenceService, PartnerPreferenceService>()
            .AddScoped<IMatchPreferenceSource, PreferenceMatchSource>();
}
