using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Infrastructure.Persistence;
using Matrimony.Preferences.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Preferences.Infrastructure;

public static class PreferencesInfrastructureRegistration
{
    public static IServiceCollection AddPreferencesInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<PreferencesDbContext>(configuration, PreferencesDbContext.SchemaName)
            .AddScoped<IPartnerPreferenceRepository, PartnerPreferenceRepository>();
}
