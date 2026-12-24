using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Values;
using Matrimony.Branch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Repositories;

public sealed class BranchTransferRepository(BranchDbContext context) : IBranchTransferRepository
{
    private IQueryable<BranchTransfer> Unfinished => context.BranchTransfers.Where(transfer => transfer.Status == BranchTransferStatus.Requested || transfer.Status == BranchTransferStatus.Accepted);

    public void Add(BranchTransfer transfer) => context.BranchTransfers.Add(transfer);

    public Task<BranchTransfer?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.BranchTransfers.FirstOrDefaultAsync(transfer => transfer.Id == id, cancellationToken);

    public Task<bool> HasUnfinishedAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        Unfinished.AnyAsync(transfer => transfer.MemberUserId == memberUserId, cancellationToken);

    public async Task<IReadOnlyList<BranchTransfer>> ListInScopeAsync(BranchScopeFilter scope, bool isUnfinishedOnly, int take, CancellationToken cancellationToken) =>
        await (isUnfinishedOnly ? Unfinished : context.BranchTransfers)
            .AsNoTracking()
            .Where(transfer => scope.IsPlatformWide || scope.TenantIds.Contains(transfer.TenantId) || scope.BranchIds.Contains(transfer.FromBranchId) || scope.BranchIds.Contains(transfer.ToBranchId))
            .OrderByDescending(transfer => transfer.RequestedOn)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BranchTransfer>> ListByMemberAsync(Guid memberUserId, int take, CancellationToken cancellationToken) =>
        await context.BranchTransfers.AsNoTracking().Where(transfer => transfer.MemberUserId == memberUserId).OrderByDescending(transfer => transfer.RequestedOn).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BranchTransfer>> ListUnfinishedByBranchesAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        await Unfinished.AsNoTracking().Where(transfer => branchIds.Contains(transfer.FromBranchId) || branchIds.Contains(transfer.ToBranchId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BranchTransfer>> ListEditableByMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await context.BranchTransfers.Where(transfer => transfer.MemberUserId == memberUserId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListMembersWithOpenMoveAsync(int take, CancellationToken cancellationToken) =>
        await context.BranchTransfers.Where(transfer => transfer.Status == BranchTransferStatus.Requested).OrderBy(transfer => transfer.RequestedOn).Take(take).Select(transfer => transfer.MemberUserId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListAcceptedIdsAsync(int take, CancellationToken cancellationToken) =>
        await context.BranchTransfers.Where(transfer => transfer.Status == BranchTransferStatus.Accepted).OrderBy(transfer => transfer.DecidedOn).Take(take).Select(transfer => transfer.Id).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BranchTransfer>> ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await context.BranchTransfers.Where(transfer => transfer.Status == BranchTransferStatus.Requested && transfer.ExpiresOn <= now).OrderBy(transfer => transfer.ExpiresOn).Take(take).ToListAsync(cancellationToken);
}
