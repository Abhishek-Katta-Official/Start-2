using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestConnectionReader(IInterestConnectionRepository connections) : IInterestConnectionReader
{
    public async Task<bool> AreConnectedAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        (await connections.FindOpenBetweenAsync(memberUserId, otherMemberUserId, cancellationToken))?.Status == InterestConnectionStatus.Active;

    public async Task<IReadOnlyList<Guid>> ListConnectedAmongAsync(Guid memberUserId, IReadOnlyCollection<Guid> otherMemberUserIds, CancellationToken cancellationToken) =>
        otherMemberUserIds.Count == 0 ? [] : await connections.ListActiveCounterpartsAsync(memberUserId, otherMemberUserIds.Distinct().ToList(), cancellationToken);
}
