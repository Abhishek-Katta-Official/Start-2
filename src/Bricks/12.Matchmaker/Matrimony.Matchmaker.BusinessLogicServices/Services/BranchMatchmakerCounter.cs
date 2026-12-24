using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class BranchMatchmakerCounter(IMatchmakerStaffRepository staff) : IBranchWorkCounter
{
    public async Task<IReadOnlyList<BranchWorkCount>> CountAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        (await staff.CountOpenByBranchAsync(branchIds, cancellationToken))
            .Select(count => new BranchWorkCount(count.Key, BranchWorkCodes.Matchmakers, count.Value))
            .ToList();
}
