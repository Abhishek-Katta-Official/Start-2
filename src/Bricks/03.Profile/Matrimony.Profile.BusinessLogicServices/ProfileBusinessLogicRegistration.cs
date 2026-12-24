using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Matching;
using Matrimony.SharedKernel.Profiles;
using Matrimony.SharedKernel.Safety;
using Matrimony.SharedKernel.Search;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Profile.BusinessLogicServices;

public static class ProfileBusinessLogicRegistration
{
    public static IServiceCollection AddProfileBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services.AddProfileHelpers().AddProfileServices();
    }

    public static IServiceCollection AddProfileOutboxDispatch(this IServiceCollection services) =>
        services.AddHostedService<ProfileOutboxSchedule>();

    private static IServiceCollection AddProfileServices(this IServiceCollection services) =>
        services
            .AddScoped<IMemberProfileService, MemberProfileService>()
            .AddScoped<IProfileEditingService, ProfileEditingService>()
            .AddScoped<IProfileLifecycleService, ProfileLifecycleService>()
            .AddScoped<IProfileVersionService, ProfileVersionService>()
            .AddScoped<IProfileMediaService, ProfileMediaService>()
            .AddScoped<IProfileDocumentService, ProfileDocumentService>()
            .AddScoped<IProfileConfigurationService, ProfileConfigurationService>()
            .AddScoped<IProfileViewService, ProfileViewService>()
            .AddScoped<IMatchProfileSource, ProfileMatchSource>()
            .AddScoped<ISearchCandidateSource, ProfileSearchCandidateSource>()
            .AddScoped<IProfileClaimReader, ProfileClaimReader>()
            .AddScoped<IProfileReferenceReader, ProfileReferenceReader>()
            .AddScoped<IProfileEventSubscriber, ProfileNotificationSubscriber>()
            .AddScoped<IProfileEventSubscriber, PhotoAccessNotificationSubscriber>()
            .AddScoped<IPrivacySafetyEventSubscriber, ProfilePrivacySafetySubscriber>()
            .AddScoped<IPhotoAccessRequestService, PhotoAccessRequestService>()
            .AddScoped<ProfileOutboxDispatcher>()
            .AddScoped<ProfileMetricsBackfill>();

    private static IServiceCollection AddProfileHelpers(this IServiceCollection services) =>
        services
            .AddScoped<ProfileClock>().AddScoped<ProfileFieldConfigurationResolver>().AddScoped<ProfileEventWriter>()
            .AddScoped<ProfileVersionRecorder>().AddScoped<ProfileMetricsRefresher>().AddScoped<ProfileChangeCommitter>().AddScoped<ProfileCreator>()
            .AddScoped<ProfileLoader>().AddScoped<ProfileEditRecorder>().AddScoped<ProfileResponseBuilder>().AddScoped<ProfileSectionEditor>()
            .AddScoped<ProfileLifecycleRunner>().AddScoped<ProfileRegistrar>().AddScoped<ProfileFileStore>().AddScoped<StaffScopeGuard>()
            .AddScoped<ProfileAccessResolver>().AddScoped<PhotoViewerRelationReader>().AddScoped<ProfilePhotoExposer>().AddScoped<ProfilePhotoCounter>().AddScoped<ProfilePhotoWriter>().AddScoped<ProfilePhotoModerator>()
            .AddScoped<ProfileDocumentWriter>().AddScoped<ProfileVersionRestorer>().AddScoped<ProfileConfigurationAuthority>()
            .AddScoped<ProfileConfigurationLayerReader>().AddScoped<ProfileFieldSettingWriter>()
            .AddScoped<PhotoRequestAuthority>().AddScoped<PhotoRequestGate>().AddScoped<PhotoRequestRecorder>().AddScoped<PhotoRequestCreator>()
            .AddScoped<PhotoRequestFinder>().AddScoped<PhotoRequestBlockCloser>().AddScoped<PhotoRequestResponseBuilder>().AddScoped<ProfileViewerContextReader>().AddScoped<ProfileViewBatchResolver>();
}
