using Matrimony.DataLayer;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Infrastructure.Persistence;
using Matrimony.Preferences.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Preferences.Infrastructure;

public static class PreferencesInfrastructureRegistration
{
    public static IServiceCollection AddPreferencesInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<PreferencesDbContext>(configuration, PreferencesDbContext.SchemaName)
            .AddScoped<IPartnerPreferenceRepository, PartnerPreferenceRepository>()
            .AddScoped<IPreferenceVersionRepository, PreferenceVersionRepository>()
            .AddScoped<IPreferenceChangeAuditRepository, PreferenceChangeAuditRepository>()
            .AddScoped<IPreferenceFieldSettingRepository, PreferenceFieldSettingRepository>()
            .AddScoped<IPreferenceTemplateRepository, PreferenceTemplateRepository>()
            .AddScoped<IPreferenceOutboxRepository, PreferenceOutboxRepository>()
            .AddScoped<IPreferenceUnitOfWork, PreferenceUnitOfWork>();
}
