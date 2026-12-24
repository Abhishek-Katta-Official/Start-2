using Matrimony.Member.Domain.Repositories;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class BranchMemberCounter(IMemberAccountRepository accounts) : IBranchWorkCounter
{
    public async Task<IReadOnlyList<BranchWorkCount>> CountAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        (await accounts.CountOpenByBranchAsync(branchIds, cancellationToken))
            .Select(count => new BranchWorkCount(count.Key, BranchWorkCodes.Members, count.Value))
            .ToList();
}
