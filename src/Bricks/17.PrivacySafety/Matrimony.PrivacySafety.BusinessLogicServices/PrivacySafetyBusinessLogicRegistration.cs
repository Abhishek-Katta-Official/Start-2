using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Safety;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.PrivacySafety.BusinessLogicServices;

public static class PrivacySafetyBusinessLogicRegistration
{
    public static IServiceCollection AddPrivacySafetyBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services.AddPrivacySafetyHelpers().AddPrivacySafetyServices();
    }

    public static IServiceCollection AddPrivacySafetySchedule(this IServiceCollection services) =>
        services.AddHostedService<PrivacySafetySchedule>();

    private static IServiceCollection AddPrivacySafetyServices(this IServiceCollection services) =>
        services
            .AddScoped<IMemberBlockService, MemberBlockService>()
            .AddScoped<IConsentService, ConsentService>()
            .AddScoped<IPrivacyPreferenceService, PrivacyPreferenceService>()
            .AddScoped<ISafetyReportService, SafetyReportService>()
            .AddScoped<IModerationService, ModerationService>()
            .AddScoped<IRestrictionService, RestrictionService>()
            .AddScoped<IDataSubjectRequestService, DataSubjectRequestService>()
            .AddScoped<IPrivacyOversightService, PrivacyOversightService>()
            .AddScoped<IMemberBlockReader, MemberBlockReader>()
            .AddScoped<IConsentReader, ConsentReader>()
            .AddScoped<ISafetyReportSubmitter, SafetyReportSubmitter>()
            .AddScoped<IPrivacyPolicyDecider, PrivacyPolicyDecider>()
            .AddScoped<IActivityVisibilityReader, ActivityVisibilityReader>()
            .AddScoped<PrivacySafetyOutboxDispatcher>()
            .AddScoped<RestrictionExpiryRunner>()
            .AddScoped<RegistrationConsentImportRunner>()
            .AddScoped<RegistrationConsentBackfill>()
            .AddScoped<IMemberEventSubscriber, PrivacySafetyMemberEventSubscriber>();

    private static IServiceCollection AddPrivacySafetyHelpers(this IServiceCollection services) =>
        services
            .AddScoped<PrivacySafetyRecorder>().AddScoped<PrivacySafetyCommitter>().AddScoped<BlockRecorder>().AddScoped<ConsentCapturer>()
            .AddScoped<ConsentTextPublisher>().AddScoped<PrivacyDecisionFactsReader>().AddScoped<WithheldSubjectsReader>().AddScoped<SafetyReportIntake>()
            .AddScoped<ModerationCaseRouter>().AddScoped<ModerationScope>().AddScoped<CaseReportFollower>().AddScoped<RestrictionEvents>()
            .AddScoped<RestrictionIssuer>().AddScoped<ModerationActionTaker>().AddScoped<RestrictionLoader>().AddScoped<AppealHandler>()
            .AddScoped<DataSubjectRequestHandler>().AddScoped<PrivacyPreferenceChanger>().AddScoped<BlockedMemberNamer>()
            .AddScoped<RegistrationConsentImporter>();
}
