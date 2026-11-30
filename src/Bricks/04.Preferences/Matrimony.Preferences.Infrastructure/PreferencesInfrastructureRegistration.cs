using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Preferences.Infrastructure;

public static class PreferencesInfrastructureRegistration
{
    public static IServiceCollection AddPreferencesInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IPartnerPreferenceRepository, InMemoryPartnerPreferenceRepository>();
}
