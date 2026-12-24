using Matrimony.Branch.Domain.Repositories;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchMoveCounter(IBranchTransferRepository transfers) : IBranchWorkCounter
{
    public async Task<IReadOnlyList<BranchWorkCount>> CountAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken)
    {
        var open = await transfers.ListUnfinishedByBranchesAsync(branchIds, cancellationToken);
        return branchIds.Select(branchId => new BranchWorkCount(branchId, BranchWorkCodes.Moves, open.Count(transfer => transfer.FromBranchId == branchId || transfer.ToBranchId == branchId))).ToList();
    }
}
