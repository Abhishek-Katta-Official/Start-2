using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Values;

namespace Matrimony.Branch.Tests.Fakes;

public sealed class InMemoryBranchStore : IBureauBranchRepository, IBranchCalendarRepository, IBranchHistoryRepository, IBranchTransferRepository, IBranchOutboxRepository, IBranchUnitOfWork
{
    private readonly List<Action> pending = [];

    public List<BureauBranch> Branches { get; } = [];

    public List<BranchOpeningPeriod> Periods { get; } = [];

    public List<BranchClosedDate> ClosedDates { get; } = [];

    public List<BranchHistoryEntry> History { get; } = [];

    public List<BranchTransfer> Transfers { get; } = [];

    public List<BranchOutboxMessage> Outbox { get; } = [];

    public int ConflictsLeft { get; set; }

    public void Add(BureauBranch branch) => pending.Add(() => Branches.Add(branch));

    public void Add(BranchHistoryEntry entry) => pending.Add(() => History.Add(entry));

    public void Add(BranchTransfer transfer) => pending.Add(() => Transfers.Add(transfer));

    public void Add(BranchOutboxMessage message) => pending.Add(() => Outbox.Add(message));

    public void Reset() => pending.Clear();

    public Task<int?> TrySaveChangesAsync(CancellationToken cancellationToken)
    {
        var isSaved = ConflictsLeft-- <= 0;
        if (isSaved) pending.ForEach(add => add());
        pending.Clear();
        return Task.FromResult<int?>(isSaved ? 0 : null);
    }

    public Task ReplaceAsync(Guid branchId, OpeningCalendar calendar, CancellationToken cancellationToken)
    {
        pending.Add(() => Replace(branchId, calendar));
        return Task.CompletedTask;
    }

    public void Replace(Guid branchId, OpeningCalendar calendar)
    {
        Periods.RemoveAll(period => period.BranchId == branchId);
        ClosedDates.RemoveAll(date => date.BranchId == branchId);
        Periods.AddRange(calendar.Periods.Select(period => BranchOpeningPeriod.Create(branchId, period)));
        ClosedDates.AddRange(calendar.ClosedDates.Select(date => BranchClosedDate.Create(branchId, date)));
    }

    public Task<BureauBranch?> FindInAnyTenantAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(Branches.FirstOrDefault(branch => branch.Id == id));

    public Task<BureauBranch?> FindFirstOfTenantAcrossScopesForProvisioningAsync(Guid tenantId, CancellationToken cancellationToken) => Task.FromResult(Branches.FirstOrDefault(branch => branch.TenantId == tenantId));

    public Task<IReadOnlyList<BureauBranch>> ListAsync(CancellationToken cancellationToken) => ToTask(Branches);

    public Task<IReadOnlyList<BureauBranch>> ListActiveInAnyTenantAsync(CancellationToken cancellationToken) => ToTask(Branches.Where(branch => branch.IsActive));

    public Task<IReadOnlyList<BureauBranch>> ListInScopeAsync(BranchScopeFilter scope, CancellationToken cancellationToken) =>
        ToTask(Branches.Where(branch => scope.IsPlatformWide || scope.TenantIds.Contains(branch.TenantId) || scope.BranchIds.Contains(branch.Id)));

    public Task<IReadOnlyList<BureauBranch>> ListInAnyTenantAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) => ToTask(Branches.Where(branch => ids.Contains(branch.Id)));

    public Task<bool> IsCodeTakenAsync(Guid tenantId, string code, CancellationToken cancellationToken) => Task.FromResult(Branches.Any(branch => branch.TenantId == tenantId && branch.Code == code));

    public Task<bool> HasOtherHeadOfficeAsync(BureauBranch branch, CancellationToken cancellationToken) =>
        Task.FromResult(Branches.Any(other => other.Id != branch.Id && other.TenantId == branch.TenantId && other is { IsActive: true, Kind: BranchKind.HeadOffice }));

    public Task<IReadOnlyList<BranchOpeningPeriod>> ListPeriodsAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) => ToTask(Periods.Where(period => branchIds.Contains(period.BranchId)));

    public Task<IReadOnlyList<BranchClosedDate>> ListClosedDatesAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) => ToTask(ClosedDates.Where(date => branchIds.Contains(date.BranchId)));

    public Task<IReadOnlyList<BranchHistoryEntry>> ListLatestAsync(Guid branchId, int take, CancellationToken cancellationToken) => ToTask(History.Where(entry => entry.BranchId == branchId).Reverse().Take(take));

    public Task<BranchTransfer?> FindAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(Transfers.FirstOrDefault(transfer => transfer.Id == id));

    public Task<bool> HasUnfinishedAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(Transfers.Any(transfer => transfer.MemberUserId == memberUserId && IsUnfinished(transfer)));

    public Task<IReadOnlyList<BranchTransfer>> ListInScopeAsync(BranchScopeFilter scope, bool isUnfinishedOnly, int take, CancellationToken cancellationToken) =>
        ToTask(Transfers.Where(transfer => (scope.IsPlatformWide || scope.TenantIds.Contains(transfer.TenantId) || scope.BranchIds.Contains(transfer.FromBranchId) || scope.BranchIds.Contains(transfer.ToBranchId)) && (!isUnfinishedOnly || IsUnfinished(transfer))));

    public Task<IReadOnlyList<BranchTransfer>> ListByMemberAsync(Guid memberUserId, int take, CancellationToken cancellationToken) => ToTask(Transfers.Where(transfer => transfer.MemberUserId == memberUserId));

    public Task<IReadOnlyList<BranchTransfer>> ListUnfinishedByBranchesAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        ToTask(Transfers.Where(transfer => IsUnfinished(transfer) && (branchIds.Contains(transfer.FromBranchId) || branchIds.Contains(transfer.ToBranchId))));

    public Task<IReadOnlyList<BranchTransfer>> ListEditableByMemberAsync(Guid memberUserId, CancellationToken cancellationToken) => ToTask(Transfers.Where(transfer => transfer.MemberUserId == memberUserId));

    public Task<IReadOnlyList<Guid>> ListMembersWithOpenMoveAsync(int take, CancellationToken cancellationToken) => ToTask(Transfers.Where(transfer => transfer.IsOpen).Select(transfer => transfer.MemberUserId));

    public Task<IReadOnlyList<Guid>> ListAcceptedIdsAsync(int take, CancellationToken cancellationToken) => ToTask(Transfers.Where(transfer => transfer.Status == BranchTransferStatus.Accepted).Select(transfer => transfer.Id));

    public Task<IReadOnlyList<BranchTransfer>> ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) => ToTask(Transfers.Where(transfer => transfer.IsOpen && transfer.ExpiresOn <= now));

    public Task<IReadOnlyList<BranchOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) => ToTask(Outbox.Where(message => message.PublishedOn is null));

    private static bool IsUnfinished(BranchTransfer transfer) => transfer.Status is BranchTransferStatus.Requested or BranchTransferStatus.Accepted;

    private static Task<IReadOnlyList<TItem>> ToTask<TItem>(IEnumerable<TItem> items) => Task.FromResult<IReadOnlyList<TItem>>(items.ToList());
}
