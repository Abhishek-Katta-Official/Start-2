using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Profiles;
using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.BusinessLogicServices.Helpers;
using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Matrimony.Verification.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Verification.BusinessLogicServices;

public static class VerificationBusinessLogicRegistration
{
    public static IServiceCollection AddVerificationBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services.AddVerificationHelpers().AddVerificationServices().AddVerificationSubscribers();
    }

    public static IServiceCollection AddVerificationSchedule(this IServiceCollection services) =>
        services.AddHostedService<VerificationSchedule>();

    private static IServiceCollection AddVerificationServices(this IServiceCollection services) =>
        services
            .AddScoped<IVerificationCentreService, VerificationCentreService>()
            .AddScoped<IVerificationReviewService, VerificationReviewService>()
            .AddScoped<IVerificationStatusReader, VerificationStatusReader>()
            .AddScoped<VerificationOutboxDispatcher>()
            .AddScoped<VerificationUpkeepRunner>()
            .AddScoped<VerificationClaimWatcher>()
            .AddScoped<VerificationMemberForgetter>();

    private static IServiceCollection AddVerificationSubscribers(this IServiceCollection services) =>
        services
            .AddScoped<IProfileEventSubscriber, VerificationProfileEventSubscriber>()
            .AddScoped<IMemberEventSubscriber, VerificationMemberEventSubscriber>()
            .AddScoped<IVerificationEventSubscriber, VerificationNotificationSubscriber>();

    private static IServiceCollection AddVerificationHelpers(this IServiceCollection services) =>
        services
            .AddScoped<VerificationRecorder>().AddScoped<VerificationPeople>().AddScoped<VerificationCommitter>().AddScoped<VerificationCaseLoader>().AddScoped<EvidenceVault>()
            .AddScoped<VerificationCaseCloser>().AddScoped<VerificationRequester>().AddScoped<EvidenceWriter>().AddScoped<VerificationDecisionMaker>();
}
