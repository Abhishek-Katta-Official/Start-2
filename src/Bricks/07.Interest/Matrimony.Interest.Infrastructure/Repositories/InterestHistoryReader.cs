using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestHistoryReader(IInterestRequestRepository interests) : IInterestHistoryReader
{
    public async Task<IReadOnlyList<InterestContact>> ListContactsAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        InterestHistoryRules.Summarize(memberUserId, await interests.ListContactedAsync(memberUserId, cancellationToken));
}
