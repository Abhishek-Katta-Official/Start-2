using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Values;

namespace Matrimony.Branch.Domain.Repositories;

public interface IBranchTransferRepository
{
    void Add(BranchTransfer transfer);

    Task<BranchTransfer?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> HasUnfinishedAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<BranchTransfer>> ListInScopeAsync(BranchScopeFilter scope, bool isUnfinishedOnly, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<BranchTransfer>> ListByMemberAsync(Guid memberUserId, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<BranchTransfer>> ListUnfinishedByBranchesAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<BranchTransfer>> ListEditableByMemberAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListMembersWithOpenMoveAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<Guid>> ListAcceptedIdsAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<BranchTransfer>> ListDueAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);
}
