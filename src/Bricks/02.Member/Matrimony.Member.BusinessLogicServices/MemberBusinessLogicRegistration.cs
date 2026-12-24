using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Services;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Matchmaking;
using Matrimony.SharedKernel.Members;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Member.BusinessLogicServices;

public static class MemberBusinessLogicRegistration
{
    public static IServiceCollection AddMemberBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services.AddMemberHelpers().AddMemberWorkflowHelpers().AddMemberServices();
    }

    public static IServiceCollection AddMemberOutboxDispatch(this IServiceCollection services) =>
        services.AddHostedService<MemberOutboxSchedule>();

    private static IServiceCollection AddMemberServices(this IServiceCollection services) =>
        services
            .AddScoped<IMemberAccountService, MemberAccountService>()
            .AddScoped<IMemberRegistrationService, MemberRegistrationService>()
            .AddScoped<IMemberLifecycleService, MemberLifecycleService>()
            .AddScoped<IMemberUserService, MemberUserService>()
            .AddScoped<IMemberTenantService, MemberTenantService>()
            .AddScoped<IMemberRecordService, MemberRecordService>()
            .AddScoped<IMemberClosureService, MemberClosureService>()
            .AddScoped<IMemberMergeService, MemberMergeService>()
            .AddScoped<IMemberAdministrationService, MemberAdministrationService>()
            .AddScoped<IMemberAccessReader, MemberAccessReader>()
            .AddScoped<IMemberPlacementReader, MemberPlacementReader>()
            .AddScoped<IMemberConsentReader, MemberConsentReader>()
            .AddScoped<IMemberStatusReader, MemberStatusReader>()
            .AddScoped<IAssistedMemberSource, AssistedMemberSource>()
            .AddScoped<IAssistedMemberCorrector, AssistedMemberCorrector>()
            .AddScoped<IMemberBranchMover, MemberBranchMover>()
            .AddScoped<IBranchWorkCounter, BranchMemberCounter>()
            .AddScoped<IMatchmakerEventSubscriber, MemberMatchmakerSubscriber>()
            .AddScoped<IMemberEventSubscriber, MemberNotificationSubscriber>()
            .AddScoped<MemberOutboxDispatcher>();

    private static IServiceCollection AddMemberHelpers(this IServiceCollection services) =>
        services
            .AddScoped<MemberClock>().AddScoped<MemberScopeResolver>().AddScoped<StaffPermissionReader>().AddScoped<MemberLookup>()
            .AddScoped<MemberStaffScopeChecker>().AddScoped<MemberCoverageFilter>().AddScoped<MemberAccessResolver>().AddScoped<MemberAccessGuard>().AddScoped<MemberChangeCommitter>()
            .AddScoped<MemberNumberIssuer>().AddScoped<MemberDetailsReader>().AddScoped<MyMembershipReader>().AddScoped<TenantScopeGuard>()
            .AddScoped<MemberFieldConfigurationResolver>().AddScoped<MemberFieldSettingWriter>().AddScoped<FieldScopeAuthority>()
            .AddScoped<MemberCatalogueWriter>().AddScoped<MemberSequenceWriter>().AddScoped<MemberRelationshipReader>().AddScoped<MemberRecordWriter>();

    private static IServiceCollection AddMemberWorkflowHelpers(this IServiceCollection services) =>
        services
            .AddScoped<RegistrationSubjectResolver>().AddScoped<RegistrationBureauResolver>().AddScoped<RegistrationPlanner>().AddScoped<LegacyRegistrationPlanner>()
            .AddScoped<MemberRegistrar>().AddScoped<MemberBureauWriter>().AddScoped<MemberBureauSync>().AddScoped<MemberTransferWriter>()
            .AddScoped<MemberStartFlow>().AddScoped<MemberMatchmakerLink>().AddScoped<MemberDuplicateChecker>().AddScoped<MemberLinkManager>().AddScoped<MemberGrantWriter>()
            .AddScoped<MemberLifecycleChanger>().AddScoped<MemberClosureWorkflow>().AddScoped<MemberMergeLinkMover>().AddScoped<MemberMergeRecordMover>()
            .AddScoped<MemberMergeExecutor>().AddScoped<MemberMergePreviewer>();
}
