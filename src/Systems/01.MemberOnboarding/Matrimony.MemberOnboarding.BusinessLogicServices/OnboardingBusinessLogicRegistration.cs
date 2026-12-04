using Matrimony.SharedKernel.Preferences;
using Matrimony.MemberOnboarding.BusinessLogicServices.Helpers;
using Matrimony.MemberOnboarding.BusinessLogicServices.Interfaces;
using Matrimony.MemberOnboarding.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Profiles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.MemberOnboarding.BusinessLogicServices;

public static class OnboardingBusinessLogicRegistration
{
    public static IServiceCollection AddOnboardingBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services
            .AddScoped<OnboardingFactsReader>().AddScoped<OnboardingNotifier>().AddScoped<OnboardingRefresher>().AddScoped<OnboardingCaseLoader>()
            .AddScoped<OnboardingScopeFilter>().AddScoped<OnboardingProfileActions>()
            .AddScoped<IOnboardingService, OnboardingService>()
            .AddScoped<IProfileEventSubscriber, OnboardingProfileEventSubscriber>()
            .AddScoped<IMemberEventSubscriber, OnboardingMemberEventSubscriber>()
            .AddScoped<IPreferenceEventSubscriber, OnboardingPreferenceEventSubscriber>();
    }
}
