using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.Tests.Fakes;

public sealed class InMemoryMatchmakerStore : IMatchmakerStaffRepository, IMatchmakerAssignmentRepository, IMatchmakerDelegationRepository, IMatchmakerProposalRepository, IMatchmakerActivityRepository, IMatchmakerOutboxRepository, IMatchmakerUnitOfWork, IMatchmakerMemberEraser
{
    private readonly List<Action> pendingAdds = [];

    public List<MatchmakerStaff> Staff { get; } = [];

    public List<MatchmakerAssignment> Assignments { get; } = [];

    public List<MatchmakerDelegation> Delegations { get; } = [];

    public List<MatchmakerProposal> Proposals { get; } = [];

    public List<MatchmakerActivity> Activities { get; } = [];

    public List<MatchmakerOutboxMessage> Outbox { get; } = [];

    public List<Guid> ErasedMembers { get; } = [];

    public int ConflictsLeft { get; set; }

    public int SaveCount { get; private set; }

    public MatchmakerAssignment Add(MatchmakerAssignment assignment) => Track(Assignments, assignment);

    public MatchmakerDelegation Add(MatchmakerDelegation delegation) => Track(Delegations, delegation);

    public MatchmakerProposal Add(MatchmakerProposal proposal) => Track(Proposals, proposal);

    public MatchmakerStaff Add(MatchmakerStaff matchmaker) => Track(Staff, matchmaker);

    public Task<bool> HasOpenRecordAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult(Staff.Any(item => item.UserId == userId && item.Status != MatchmakerStaffStatus.Archived));

    public Task<IReadOnlyDictionary<Guid, int>> CountOpenByBranchAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, int>>(Staff.Where(item => branchIds.Contains(item.BranchId) && item.Status != MatchmakerStaffStatus.Archived).GroupBy(item => item.BranchId).ToDictionary(group => group.Key, group => group.Count()));

    public Task<IReadOnlyList<MatchmakerActivity>> ListAboutRecordAsync(Guid matchmakerId, int take, CancellationToken cancellationToken) => ToTask(Activities.Where(item => item.MatchmakerId == matchmakerId && item.MemberUserId is null).Reverse().Take(take));

    public Task<IReadOnlyDictionary<Guid, bool>> ListUndeliveredMembersAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, bool>>(Outbox.Where(item => item.PublishedOn is null).GroupBy(item => item.MemberUserId).ToDictionary(group => group.Key, group => group.Any(item => item.AttemptCount < MatchmakerOutboxMessage.MaximumAttempts)));

    public void Add(MatchmakerActivity activity) => Track(Activities, activity);

    public void Add(MatchmakerOutboxMessage message) => Track(Outbox, message);

    public void Reset() => pendingAdds.Clear();

    public Task<int?> TrySaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount++;
        var isSaved = ConflictsLeft-- <= 0;
        if (isSaved) pendingAdds.ForEach(add => add());
        pendingAdds.Clear();
        return Task.FromResult<int?>(isSaved ? 0 : null);
    }

    public Task EraseAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        ErasedMembers.Add(memberUserId);
        return Task.CompletedTask;
    }

    Task<MatchmakerStaff?> IMatchmakerStaffRepository.FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(Staff.FirstOrDefault(item => item.Id == id));

    public Task<IReadOnlyList<MatchmakerStaff>> ListAsync(CancellationToken cancellationToken) => ToTask(Staff);

    public Task<MatchmakerStaff?> FindInAnyTenantAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(Staff.FirstOrDefault(item => item.Id == id));

    public Task<IReadOnlyList<MatchmakerStaff>> ListInAnyTenantAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) => ToTask(Staff.Where(item => ids.Contains(item.Id)));

    public Task<IReadOnlyList<MatchmakerStaff>> ListInScopeAsync(MatchmakerScopeFilter scope, CancellationToken cancellationToken) =>
        ToTask(Staff.Where(item => scope.IsPlatformWide || scope.TenantIds.Contains(item.TenantId) || scope.BranchIds.Contains(item.BranchId)));

    Task<MatchmakerAssignment?> IMatchmakerAssignmentRepository.FindActiveAsync(Guid memberUserId, CancellationToken cancellationToken) => ReadActiveAsync(memberUserId, cancellationToken);

    public void RequireUnchanged(MatchmakerAssignment assignment) => Assert.Contains(assignment, Assignments);

    public Task<MatchmakerAssignment?> ReadActiveAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(Assignments.FirstOrDefault(item => item.MemberUserId == memberUserId && item.IsActive));

    public Task<MatchmakerAssignment?> ReadServingAsync(Guid memberUserId, Guid matchmakerUserId, DateTimeOffset servedOn, CancellationToken cancellationToken) =>
        Task.FromResult(Assignments.LastOrDefault(item => item.MemberUserId == memberUserId && item.MatchmakerUserId == matchmakerUserId && item.AssignedOn <= servedOn && (item.EndedOn is null || item.EndedOn >= servedOn)));

    Task<IReadOnlyList<MatchmakerAssignment>> IMatchmakerAssignmentRepository.ListByMemberAsync(Guid memberUserId, CancellationToken cancellationToken) => ToTask(Assignments.Where(item => item.MemberUserId == memberUserId).Reverse());

    public Task<IReadOnlyList<MatchmakerAssignment>> ListActiveByMatchmakerUserAsync(Guid matchmakerUserId, CancellationToken cancellationToken) => ToTask(Assignments.Where(item => item.IsActive && item.MatchmakerUserId == matchmakerUserId));

    public Task<IReadOnlyList<MatchmakerAssignment>> ListActiveInScopeAsync(MatchmakerScopeFilter scope, CancellationToken cancellationToken) =>
        ToTask(Assignments.Where(item => item.IsActive && (scope.IsPlatformWide || scope.TenantIds.Contains(item.TenantId) || scope.BranchIds.Contains(item.BranchId))));

    public Task<int> CountActiveAsync(Guid matchmakerId, CancellationToken cancellationToken) => Task.FromResult(Assignments.Count(item => item.IsActive && item.MatchmakerId == matchmakerId));

    public Task<IReadOnlyList<MatchmakerCaseload>> ListCaseloadsAsync(IReadOnlyCollection<Guid> matchmakerIds, CancellationToken cancellationToken) =>
        ToTask(Assignments.Where(item => item.IsActive && matchmakerIds.Contains(item.MatchmakerId)).GroupBy(item => item.MatchmakerId).Select(group => new MatchmakerCaseload(group.Key, group.Count(), group.Count(item => item.ChangeRequestedOn is not null))));

    public Task<IReadOnlySet<Guid>> ListEverAssignedMembersAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlySet<Guid>>(Assignments.Select(item => item.MemberUserId).ToHashSet());

    Task<MatchmakerDelegation?> IMatchmakerDelegationRepository.FindActiveAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        Task.FromResult(Delegations.FirstOrDefault(item => item.MemberUserId == memberUserId && item.Status == MatchmakerDelegationStatus.Active));

    public Task<MatchmakerDelegation?> ReadLatestAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(Delegations.LastOrDefault(item => item.MemberUserId == memberUserId));

    public Task<IReadOnlyList<MatchmakerDelegation>> ListEffectiveAsync(IReadOnlyCollection<Guid> memberUserIds, DateTimeOffset now, CancellationToken cancellationToken) => ToTask(Delegations.Where(item => memberUserIds.Contains(item.MemberUserId) && item.IsEffective(now)));

    Task<IReadOnlyList<MatchmakerDelegation>> IMatchmakerDelegationRepository.ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) => ToTask(Delegations.Where(item => item.Status == MatchmakerDelegationStatus.Active && item.ExpiresOn <= now));

    Task<MatchmakerProposal?> IMatchmakerProposalRepository.FindAsync(Guid memberUserId, Guid proposalId, CancellationToken cancellationToken) => Task.FromResult(Proposals.FirstOrDefault(item => item.Id == proposalId && item.MemberUserId == memberUserId));

    public Task<IReadOnlyList<MatchmakerProposal>> ListPresentedAsync(Guid memberUserId, CancellationToken cancellationToken) => ToTask(Proposals.Where(item => item.MemberUserId == memberUserId && item.Status == MatchmakerProposalStatus.Presented));

    Task<IReadOnlyList<MatchmakerProposal>> IMatchmakerProposalRepository.ListLatestAsync(Guid memberUserId, Guid? tenantId, int take, CancellationToken cancellationToken) =>
        ToTask(Proposals.Where(item => item.MemberUserId == memberUserId && (tenantId is null || item.TenantId == tenantId)).Reverse());

    public Task<IReadOnlyDictionary<Guid, int>> CountOpenAsync(IReadOnlyCollection<Guid> memberUserIds, DateTimeOffset now, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, int>>(Proposals.Where(item => memberUserIds.Contains(item.MemberUserId) && item.IsOpen(now)).GroupBy(item => item.MemberUserId).ToDictionary(group => group.Key, group => group.Count()));

    Task<IReadOnlyList<MatchmakerProposal>> IMatchmakerProposalRepository.ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) => ToTask(Proposals.Where(item => item.Status == MatchmakerProposalStatus.Presented && item.ExpiresOn <= now));

    public Task<bool> IsRecordedAsync(Guid sourceEventId, Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(Activities.Any(item => item.SourceEventId == sourceEventId && item.MemberUserId == memberUserId));

    Task<IReadOnlyList<MatchmakerActivity>> IMatchmakerActivityRepository.ListLatestAsync(Guid memberUserId, Guid? tenantId, int take, CancellationToken cancellationToken) =>
        ToTask(Activities.Where(item => item.MemberUserId == memberUserId && (tenantId is null || item.TenantId == tenantId)).Reverse());

    public Task<IReadOnlyList<MatchmakerOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) => ToTask(Outbox.Where(item => item.PublishedOn is null));

    private static Task<IReadOnlyList<TItem>> ToTask<TItem>(IEnumerable<TItem> items) => Task.FromResult<IReadOnlyList<TItem>>(items.ToList());

    private TItem Track<TItem>(List<TItem> list, TItem item)
    {
        pendingAdds.Add(() => list.Add(item));
        return item;
    }
}
