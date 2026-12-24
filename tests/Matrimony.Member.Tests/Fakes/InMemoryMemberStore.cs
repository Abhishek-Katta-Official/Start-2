using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Queries;
using Matrimony.Member.Domain.Repositories;

namespace Matrimony.Member.Tests.Fakes;

public sealed class InMemoryMemberStore : IMemberAccountRepository, IMemberTenantRepository, IMemberUnitOfWork
{
    public List<MemberAccount> Members { get; } = [];

    public List<MemberTenant> Tenants { get; } = [];

    public List<MemberBranchHistory> History { get; } = [];

    public Exception? SaveFailure { get; set; }

    public int SaveCount { get; private set; }

    public void Reset()
    {
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        SaveCount++;
        return SaveFailure is { } failure ? Task.FromException<int>(failure) : Task.FromResult(0);
    }

    public MemberAccount Add(MemberAccount entity) => AddTo(Members, entity);

    public MemberTenant Add(MemberTenant entity) => AddTo(Tenants, entity);

    public MemberBranchHistory Add(MemberBranchHistory entity) => AddTo(History, entity);

    public Task<MemberAccount?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(Members.FirstOrDefault(member => member.Id == id));

    public Task<MemberAccount?> FindByUserAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult(Members.FirstOrDefault(member => member.UserId == userId));

    public Task<MemberAccount?> FindByNumberAsync(string memberNumber, CancellationToken cancellationToken) => Task.FromResult(Members.FirstOrDefault(member => member.MemberNumber == memberNumber));

    public Task<MemberAccount?> FindByPublicIdAsync(Guid publicId, CancellationToken cancellationToken) => Task.FromResult(Members.FirstOrDefault(member => member.PublicId == publicId));

    public Task<IReadOnlyList<MemberAccount>> ListAsync(CancellationToken cancellationToken) => ToTask(Members);

    public Task<IReadOnlyList<MemberAccount>> ListByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) => ToTask(Members.Where(member => ids.Contains(member.Id)));

    public Task<IReadOnlyList<MemberAccount>> ListByUsersAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken) => ToTask(Members.Where(member => userIds.Contains(member.UserId)));

    public Task<IReadOnlyList<MemberAccount>> ListByMatchmakerAsync(Guid matchmakerId, CancellationToken cancellationToken) => ToTask(Members.Where(member => member.MatchmakerId == matchmakerId));

    public Task<IReadOnlyList<MemberAccount>> ListWithMatchmakerAsync(CancellationToken cancellationToken) => ToTask(Members.Where(member => member.MatchmakerId is not null && !member.IsTerminal));

    public Task<IReadOnlyDictionary<Guid, int>> CountOpenByBranchAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, int>>(branchIds.ToDictionary(id => id, id => Members.Count(member => member.BranchId == id)));

    public Task<MemberSearchResult> SearchAsync(MemberSearchCriteria criteria, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<MemberTenant>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken) => ListByMemberInAnyTenantAsync(memberId, cancellationToken);

    public Task<IReadOnlyList<MemberTenant>> ListByMemberInAnyTenantAsync(Guid memberId, CancellationToken cancellationToken) => ToTask(Tenants.Where(membership => membership.MemberId == memberId));

    public Task<IReadOnlyList<MemberTenant>> ListActiveByMembersAsync(IReadOnlyCollection<Guid> memberIds, CancellationToken cancellationToken) => ToTask(Tenants.Where(membership => membership.IsActive && memberIds.Contains(membership.MemberId)));

    public Task<bool> IsExternalReferenceTakenAsync(Guid tenantId, string externalReference, Guid? exceptMemberId, CancellationToken cancellationToken) => Task.FromResult(false);

    public Task<IReadOnlyList<MemberBranchHistory>> ListBranchHistoryAsync(Guid memberId, CancellationToken cancellationToken) => ToTask(History.Where(assignment => assignment.MemberId == memberId));

    private static TItem AddTo<TItem>(List<TItem> items, TItem item)
    {
        items.Add(item);
        return item;
    }

    private static Task<IReadOnlyList<TItem>> ToTask<TItem>(IEnumerable<TItem> items) => Task.FromResult<IReadOnlyList<TItem>>(items.ToList());
}
