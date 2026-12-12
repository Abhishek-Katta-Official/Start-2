using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestSender(
    IInterestRequestRepository interests,
    InterestEligibilityGuard eligibility,
    InterestPolicyReader policies,
    InterestSendHistoryReader histories,
    InterestReplyNudgeGuard nudges,
    InterestOpener opener,
    InterestClock clock)
{
    public async Task<InterestRequest?> FindExistingAsync(Guid senderUserId, SendInterestRequest request, CancellationToken cancellationToken) =>
        (request.IdempotencyKey.TrimToNull() is { } key ? await interests.FindByIdempotencyKeyAsync(senderUserId, key, cancellationToken) : null) is { } replayed && replayed.ReceiverUserId == request.ReceiverUserId
            ? replayed
            : await interests.FindOpenAsync(senderUserId, request.ReceiverUserId, cancellationToken);

    public async Task<InterestRequest> SendAsync(InterestActor actor, SendInterestRequest request, CancellationToken cancellationToken)
    {
        var change = clock.Change(actor);
        await eligibility.EnsureCanSendAsync(actor.MemberUserId, request.ReceiverUserId, cancellationToken);
        var policy = await policies.ReadForMemberAsync(actor.MemberUserId, cancellationToken);
        InterestSendingRules.EnsureAllowed(await histories.ReadAsync(actor.MemberUserId, request.ReceiverUserId, change.Now, cancellationToken), policy.Settings, change.Now);
        await nudges.EnsureCanSendAsync(policy.Settings, change, cancellationToken);
        return await opener.OpenAsync(actor, request, policy, change, cancellationToken);
    }
}
