using Matrimony.SharedKernel.Safety;
using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Interests;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Interest.BusinessLogicServices;

public static class InterestBusinessLogicRegistration
{
    public static IServiceCollection AddInterestBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<IConnectionCapabilityReader, ClosedConnectionCapabilityReader>();
        return services.AddInterestHelpers().AddInterestServices();
    }

    public static IServiceCollection AddInterestSchedule(this IServiceCollection services) =>
        services.AddHostedService<InterestSchedule>();

    private static IServiceCollection AddInterestServices(this IServiceCollection services) =>
        services
            .AddScoped<IInterestService, InterestService>()
            .AddScoped<IInterestActionService, InterestActionService>()
            .AddScoped<IInterestConnectionService, InterestConnectionService>()
            .AddScoped<IInterestModerationService, InterestModerationService>()
            .AddScoped<IInterestPolicyService, InterestPolicyService>()
            .AddScoped<IEngagementSettingsService, EngagementSettingsService>()
            .AddScoped<IInterestMaintenanceService, InterestMaintenanceService>()
            .AddScoped<InterestOutboxDispatcher>()
            .AddScoped<IInterestEventSubscriber, InterestNotificationSubscriber>()
            .AddScoped<IPrivacySafetyEventSubscriber, InterestPrivacySafetySubscriber>();

    private static IServiceCollection AddInterestHelpers(this IServiceCollection services) =>
        services
            .AddScoped<InterestClock>().AddScoped<InterestStaffScope>().AddScoped<InterestAccessGuard>().AddScoped<InterestPolicyReader>()
            .AddScoped<InterestEligibilityGuard>().AddScoped<InterestSendHistoryReader>().AddScoped<InterestEventWriter>().AddScoped<InterestAuditWriter>()
            .AddScoped<InterestCommitter>().AddScoped<InterestConnector>().AddScoped<InterestLoader>().AddScoped<InterestPeople>()
            .AddScoped<InterestSummaryReader>().AddScoped<InterestConnectionViews>().AddScoped<InterestResponseBuilder>().AddScoped<InterestInboxReader>()
            .AddScoped<InterestSafetyEnforcer>().AddScoped<InterestSafetyGate>().AddScoped<InterestActionRunner>().AddScoped<InterestReciprocator>()
            .AddScoped<InterestOpener>().AddScoped<InterestReplyNudgeGuard>().AddScoped<InterestSender>().AddScoped<InterestModerationRecorder>().AddScoped<InterestPolicyAuthority>()
            .AddScoped<InterestPolicyPublisher>();
}
