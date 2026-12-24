using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Matchmaking;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Shortlists;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Matchmaker.BusinessLogicServices;

public static class MatchmakerBusinessLogicRegistration
{
    public static IServiceCollection AddMatchmakerBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<StaffMemberGuard>();
        return services.AddMatchmakerHelpers().AddMatchmakerServices().AddMatchmakerContracts().AddMatchmakerSubscribers();
    }

    public static IServiceCollection AddMatchmakerSchedule(this IServiceCollection services) =>
        services.AddHostedService<MatchmakerSchedule>();

    private static IServiceCollection AddMatchmakerServices(this IServiceCollection services) =>
        services
            .AddScoped<IMatchmakerStaffService, MatchmakerStaffService>()
            .AddScoped<IMemberMatchmakerService, MemberMatchmakerService>()
            .AddScoped<IMatchmakerDeskService, MatchmakerDeskService>()
            .AddScoped<IMatchmakerWorkloadService, MatchmakerWorkloadService>()
            .AddScoped<IMatchmakerRecordService, MatchmakerRecordService>()
            .AddScoped<MatchmakerOutboxDispatcher>()
            .AddScoped<AssignmentRepairer>()
            .AddScoped<MatchmakerUpkeepRunner>()
            .AddScoped<AssistedMemberImporter>();

    private static IServiceCollection AddMatchmakerContracts(this IServiceCollection services) =>
        services
            .AddScoped<IMatchmakerAssigner, MatchmakerAssigner>()
            .AddScoped<IBranchWorkCounter, BranchMatchmakerCounter>()
            .AddScoped<IMatchmakerDirectory, MatchmakerDirectory>()
            .AddScoped<IMatchmakerDelegationReader, MatchmakerDelegationReader>();

    private static IServiceCollection AddMatchmakerSubscribers(this IServiceCollection services) =>
        services
            .AddScoped<IMatchmakerEventSubscriber, MatchmakerNotificationSubscriber>()
            .AddScoped<IInterestEventSubscriber, MatchmakerInterestEventSubscriber>()
            .AddScoped<IShortlistEventSubscriber, MatchmakerShortlistEventSubscriber>()
            .AddScoped<IMemberEventSubscriber, MatchmakerMemberEventSubscriber>();

    private static IServiceCollection AddMatchmakerHelpers(this IServiceCollection services) =>
        services
            .AddScoped<MatchmakerRecorder>().AddScoped<MatchmakerCommitter>().AddScoped<MatchmakerPeople>().AddScoped<MatchmakerMemberFileReader>()
            .AddScoped<AssignmentValidator>().AddScoped<AssignmentEnder>().AddScoped<AssignmentWriter>().AddScoped<ChangeRequestWriter>().AddScoped<DelegationWriter>()
            .AddScoped<CandidateGuard>().AddScoped<CandidateDirectory>().AddScoped<ProposalWriter>().AddScoped<ReportedActionWriter>()
            .AddScoped<MemberServiceGuard>().AddScoped<DeskAccess>().AddScoped<DeskAssigner>().AddScoped<DeskMemberLister>()
            .AddScoped<MatchmakerRecordWriter>().AddScoped<MatchmakerCandidateGuard>();
}
