using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Matching;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Preferences.BusinessLogicServices;

public static class PreferencesBusinessLogicRegistration
{
    public static IServiceCollection AddPreferencesBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services.AddPreferenceHelpers().AddPreferenceServices();
    }

    public static IServiceCollection AddPreferenceSchedule(this IServiceCollection services) =>
        services.AddHostedService<PreferenceSchedule>();

    private static IServiceCollection AddPreferenceServices(this IServiceCollection services) =>
        services
            .AddScoped<IPartnerPreferenceService, PartnerPreferenceService>()
            .AddScoped<IPreferenceCriteriaService, PreferenceCriteriaService>()
            .AddScoped<IPreferenceLifecycleService, PreferenceLifecycleService>()
            .AddScoped<IPreferenceVersionService, PreferenceVersionService>()
            .AddScoped<IPreferenceConfigurationService, PreferenceConfigurationService>()
            .AddScoped<IPreferenceTemplateService, PreferenceTemplateService>()
            .AddScoped<IMatchPreferenceSource, PreferenceMatchSource>()
            .AddScoped<PreferenceOutboxDispatcher>()
            .AddScoped<PreferenceExpiryRunner>()
            .AddScoped<PreferenceLegacyImporter>();

    private static IServiceCollection AddPreferenceHelpers(this IServiceCollection services) =>
        services
            .AddScoped<PreferenceClock>().AddScoped<PreferenceStaffScope>().AddScoped<PreferenceAccessGuard>().AddScoped<PreferenceFieldResolver>()
            .AddScoped<PreferenceEligibilityGuard>().AddScoped<PreferenceLoader>().AddScoped<PreferenceEventWriter>().AddScoped<PreferenceChangeRecorder>()
            .AddScoped<PreferenceCommitter>().AddScoped<PreferenceResponseBuilder>().AddScoped<PreferenceCriteriaWriter>().AddScoped<PreferenceCreator>()
            .AddScoped<PreferenceTransitions>().AddScoped<PreferenceVersionPublisher>().AddScoped<PreferenceActivator>().AddScoped<PreferenceScopeFilter>()
            .AddScoped<PreferenceConfigurationAuthority>().AddScoped<PreferenceFieldSettingWriter>().AddScoped<PreferenceTemplateApplier>().AddScoped<PreferenceTemplateValidator>();
}
