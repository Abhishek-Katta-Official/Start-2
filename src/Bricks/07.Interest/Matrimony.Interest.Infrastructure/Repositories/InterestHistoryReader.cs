using Matrimony.Interest.Domain.Repositories;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestHistoryReader(IInterestRequestRepository interests) : IInterestHistoryReader
{
    public Task<IReadOnlyList<Guid>> ListContactedCounterpartsAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        interests.ListContactedCounterpartsAsync(memberUserId, cancellationToken);
}
