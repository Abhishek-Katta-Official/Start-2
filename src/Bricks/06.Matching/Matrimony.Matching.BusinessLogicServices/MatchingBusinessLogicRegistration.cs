using Matrimony.Matching.BusinessLogicServices.Helpers;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Matching;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Matching.BusinessLogicServices;

public static class MatchingBusinessLogicRegistration
{
    public static IServiceCollection AddMatchingBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<StaffMemberGuard>();
        return services
            .AddScoped<IMatchCandidateService, MatchCandidateService>()
            .AddScoped<MatchPoolLoader>()
            .AddScoped<MemberExclusionsLoader>()
            .AddScoped<MatchPrivacyGuard>()
            .AddScoped<MatchMemberStatusFilter>()
            .AddScoped<DailyRecommendationRefresher>()
            .AddScoped<IMatchRecalculationService, MatchRecalculationService>()
            .AddScoped<IMatchRecommendationService, MatchRecommendationService>()
            .AddScoped<IMatchOverrideService, MatchOverrideService>()
            .AddScoped<IMatchScoringSettingsService, MatchScoringSettingsService>()
            .AddScoped<IMatchScoreReader, MatchScoreReader>();
    }

    public static IServiceCollection AddMatchingDailyRecalculation(this IServiceCollection services) =>
        services.AddHostedService<DailyRecalculationSchedule>();
}
