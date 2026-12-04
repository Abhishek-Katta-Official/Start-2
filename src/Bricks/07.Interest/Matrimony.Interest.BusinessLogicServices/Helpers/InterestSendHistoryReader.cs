using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestSendHistoryReader(IInterestRequestRepository interests, IInterestConnectionRepository connections, IMembershipTierReader tiers)
{
    public async Task<InterestSendHistory> ReadAsync(Guid senderUserId, Guid receiverUserId, DateTimeOffset now, CancellationToken cancellationToken) =>
        new(
            await interests.FindLatestAsync(senderUserId, receiverUserId, cancellationToken),
            await connections.FindOpenBetweenAsync(senderUserId, receiverUserId, cancellationToken),
            await interests.CountOpenSentAsync(senderUserId, cancellationToken),
            await interests.CountOpenReceivedAsync(receiverUserId, cancellationToken),
            await interests.CountSentSinceAsync(senderUserId, InterestClock.StartOfDay(now), cancellationToken),
            await tiers.HasPaidPlanAsync(senderUserId, cancellationToken));
}
