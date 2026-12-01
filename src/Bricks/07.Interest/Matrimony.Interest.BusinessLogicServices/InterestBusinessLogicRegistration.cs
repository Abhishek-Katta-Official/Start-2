using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Interest.BusinessLogicServices;

public static class InterestBusinessLogicRegistration
{
    public static IServiceCollection AddInterestBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services
            .AddScoped<InterestSendGuard>()
            .AddScoped<InterestChangeRecorder>()
            .AddScoped<InterestInboxReader>()
            .AddScoped<InterestExpirer>()
            .AddScoped<IInterestService, InterestService>()
            .AddScoped<IEngagementSettingsService, EngagementSettingsService>();
    }

    public static IServiceCollection AddInterestDailyExpiry(this IServiceCollection services) =>
        services.AddHostedService<InterestExpirySchedule>();
}
