using Matrimony.Identity.Domain.Repositories;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Identity.BusinessLogicServices.Services;

public sealed class BranchStaffCounter(IAccessControlRepository access, TimeProvider timeProvider) : IBranchWorkCounter
{
    public async Task<IReadOnlyList<BranchWorkCount>> CountAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        (await access.ListBranchAccessAsync(branchIds, timeProvider.GetUtcNow(), cancellationToken))
            .GroupBy(holder => holder.BranchId)
            .Select(group => new BranchWorkCount(group.Key, BranchWorkCodes.Staff, group.Count()))
            .ToList();
}
