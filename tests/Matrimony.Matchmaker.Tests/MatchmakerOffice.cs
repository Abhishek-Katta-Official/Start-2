using Matrimony.Matchmaker.BusinessLogicServices;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.BusinessLogicServices.Services;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.Matchmaker.Tests.Fakes;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Matchmaking;
using Matrimony.SharedKernel.Members;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matchmaker.Tests;

public sealed class MatchmakerOffice : IAsyncDisposable
{
    public static readonly Guid Tenant = Guid.NewGuid();

    public static readonly Guid Branch = Guid.NewGuid();

    private readonly ServiceProvider services;

    private readonly AsyncServiceScope scope;

    public MatchmakerOffice()
    {
        services = Register(new ServiceCollection().AddLogging()).BuildServiceProvider(validateScopes: true);
        scope = services.CreateAsyncScope();
        (Lakshmi, Kiran) = (Hire("Lakshmi P."), Hire("Kiran V."));
        EmploySupervisor();
        PlaceMember(Member);
        PublishPeople();
    }

    public InMemoryMatchmakerStore Store { get; } = new();

    public FakePlatform Platform { get; } = new();

    public MovableTimeProvider Time { get; } = new();

    public Guid Member { get; } = Guid.NewGuid();

    public Guid Candidate { get; } = Guid.NewGuid();

    public Guid Supervisor { get; } = Guid.NewGuid();

    public MatchmakerStaff Lakshmi { get; }

    public MatchmakerStaff Kiran { get; }

    public IMatchmakerAssigner Assigner => Get<IMatchmakerAssigner>();

    public IMatchmakerDelegationReader Permission => Get<IMatchmakerDelegationReader>();

    public IMemberMatchmakerService Service => Get<IMemberMatchmakerService>();

    public IMatchmakerDeskService Desk => Get<IMatchmakerDeskService>();

    public IMatchmakerRecordService Records => Get<IMatchmakerRecordService>();

    public IMatchmakerWorkloadService Workload => Get<IMatchmakerWorkloadService>();

    public MatchmakerServiceActor Self => new(Member, Member);

    public MatchmakerServiceActor AsLakshmi => new(Lakshmi.UserId, Member);

    public MatchmakerServiceActor AsKiran => new(Kiran.UserId, Member);

    public MatchmakerServiceActor AsSupervisor => new(Supervisor, Member);

    public static async Task<string> RefusalAsync(Func<Task> action) => (await Assert.ThrowsAsync<BusinessRuleException>(action)).Code;

    public TService Get<TService>()
        where TService : notnull => scope.ServiceProvider.GetRequiredService<TService>();

    public MatchmakerStaff Hire(string displayName)
    {
        var matchmaker = MatchmakerStaff.Hire(Tenant, Branch, Guid.NewGuid(), displayName);
        Store.Staff.Add(matchmaker);
        Allow(matchmaker.UserId, StaffScopeOf(Branch), MatchmakerPermissions.WorkspaceView, MatchmakerPermissions.DelegationRecord, MatchmakerPermissions.ProposalCreate);
        return matchmaker;
    }

    public void PlaceMember(Guid memberUserId) => Platform.Placements[memberUserId] = new MemberPlacement(Tenant, Branch);

    public Task ChooseAsync(MatchmakerStaff matchmaker, Guid? memberUserId = null) =>
        Assigner.AssignAsync(new MatchmakerAssignmentCommand(memberUserId ?? Member, memberUserId ?? Member, Branch, matchmaker.Id), CancellationToken.None);

    public Task<MatchmakerServiceResponse> GiveAsync(params string[] actions) =>
        Service.GrantPermissionAsync(Self, new GrantPermissionRequest(actions, 30), CancellationToken.None);

    public Task<DeskMemberDetailResponse> RecordAsync(MatchmakerServiceActor staff, params string[] actions) =>
        Desk.RecordPermissionAsync(staff, new RecordPermissionRequest(actions, 90, "Phone", "Agreed on the phone"), CancellationToken.None);

    public Task<DeskMemberDetailResponse> ProposeAsync(Guid? candidate = null, MatchmakerServiceActor? staff = null) =>
        Desk.ProposeAsync(staff ?? AsLakshmi, new ProposeCandidateRequest(candidate ?? Candidate, "Same city and similar work"), CancellationToken.None);

    public Task<bool> CanAsync(MatchmakerStaff matchmaker, string action) => Permission.AllowsAsync(matchmaker.UserId, Member, action, CancellationToken.None);

    public Task DispatchAsync() => Get<MatchmakerOutboxDispatcher>().DispatchAsync(CancellationToken.None);

    public ValueTask DisposeAsync() => services.DisposeAsync();

    public static StaffScope StaffScopeOf(Guid branchId) => new(false, [], [branchId], Tenant, branchId);

    private void EmploySupervisor() =>
        Allow(Supervisor, StaffScopeOf(Branch), MatchmakerPermissions.AssignmentView, MatchmakerPermissions.AssignmentManage, MatchmakerPermissions.CapacityManage, MatchmakerPermissions.RecordManage);

    private void PublishPeople()
    {
        Platform.OpenBranches[Branch] = Tenant;
        Platform.Publish(Member, "Female", "Asha R.");
        Platform.Publish(Candidate, "Male", "Ravi K.");
    }

    public void Allow(Guid userId, StaffScope staffScope, params string[] codes)
    {
        Platform.Scopes[userId] = staffScope;
        foreach (var code in codes) Platform.Permissions.Add((userId, code));
    }

    private IServiceCollection Register(IServiceCollection collection)
    {
        foreach (var contract in typeof(FakePlatform).GetInterfaces()) collection.AddSingleton(contract, Platform);
        foreach (var contract in typeof(InMemoryMatchmakerStore).GetInterfaces()) collection.AddSingleton(contract, Store);
        return collection.AddSingleton<TimeProvider>(Time).AddMatchmakerBusinessLogic();
    }
}
