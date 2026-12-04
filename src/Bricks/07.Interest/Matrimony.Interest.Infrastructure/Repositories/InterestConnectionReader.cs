using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestConnectionReader(IInterestConnectionRepository connections) : IInterestConnectionReader
{
    public async Task<bool> AreConnectedAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        (await connections.FindOpenBetweenAsync(memberUserId, otherMemberUserId, cancellationToken))?.Status == InterestConnectionStatus.Active;
}
