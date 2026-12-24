using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Profiles;
using Matrimony.SharedKernel.Safety;
using Matrimony.SharedKernel.Verification;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Search.BusinessLogicServices;

public static class SearchBusinessLogicRegistration
{
    public static IServiceCollection AddSearchBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services
            .AddSearchHelpers()
            .AddScoped<ICandidateSearchService, CandidateSearchService>()
            .AddScoped<ISavedSearchService, SavedSearchService>()
            .AddScoped<ISearchHistoryService, SearchHistoryService>()
            .AddScoped<ISearchConfigurationService, SearchConfigurationService>()
            .AddScoped<ISearchIndexService, SearchIndexService>()
            .AddScoped<SearchIndexRebuilder>()
            .AddScoped<CandidateRefreshJob>()
            .AddScoped<SearchActivityRefresher>()
            .AddScoped<SearchHistoryPurger>()
            .AddScoped<SavedSearchAlertRunner>()
            .AddScoped<IProfileEventSubscriber, SearchProfileEventSubscriber>()
            .AddScoped<IMemberEventSubscriber, SearchMemberEventSubscriber>()
            .AddScoped<IVerificationEventSubscriber, SearchVerificationEventSubscriber>()
            .AddScoped<IPrivacySafetyEventSubscriber, SearchPrivacySafetySubscriber>();
    }

    public static IServiceCollection AddSearchSchedule(this IServiceCollection services) =>
        services.AddHostedService<SearchSchedule>();

    private static IServiceCollection AddSearchHelpers(this IServiceCollection services) =>
        services
            .AddSingleton<SearchClock>()
            .AddSingleton<CandidateRefreshGate>()
            .AddScoped<SearchPermissionGuard>()
            .AddScoped<SearchContextResolver>()
            .AddScoped<SearchFieldResolver>()
            .AddScoped<SearchFeatureGuard>()
            .AddScoped<SearchPlanner>()
            .AddScoped<MatchScoreEnricher>()
            .AddScoped<CandidateExclusionReader>()
            .AddScoped<CandidateFinder>()
            .AddScoped<ActivityBandResolver>()
            .AddScoped<CandidateProjectionBuilder>()
            .AddScoped<CandidateEligibilityChecker>()
            .AddScoped<SearchExecutionRecorder>()
            .AddScoped<SearchRunner>()
            .AddScoped<SearchOptionsReader>()
            .AddScoped<SavedSearchLoader>()
            .AddScoped<SavedSearchDefinitionReader>()
            .AddScoped<SavedSearchMatchLister>()
            .AddScoped<SearchConfigurationAuthority>()
            .AddScoped<SearchFieldSettingWriter>();
}
