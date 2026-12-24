using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestReciprocator(IInterestRequestRepository interests, InterestConnector connector, InterestEventWriter events, IMatchmakerDelegationReader delegations)
{
    public const string Reason = "Both members sent interest to each other.";

    public async Task LinkAsync(InterestRequest interest, InterestChange change, CancellationToken cancellationToken)
    {
        var reverse = await interests.FindOpenAsync(interest.ReceiverUserId, interest.SenderUserId, cancellationToken);
        if (reverse is null || !InterestLifecycle.Allows(reverse.Status, InterestTransition.Accept) || reverse.ExpiresOn <= change.Now) return;
        if (change.Actor is { IsStaff: true } staff) await delegations.RequireAsync(staff.UserId, staff.MemberUserId, DelegatedActions.AnswerInterests, cancellationToken);
        await AcceptBothAsync(reverse, interest, change.Because(Reason), cancellationToken);
    }

    private async Task AcceptBothAsync(InterestRequest reverse, InterestRequest interest, InterestChange change, CancellationToken cancellationToken)
    {
        reverse.Accept(change, InterestReplyInput.None, InterestMessageRules.AbsoluteMaximumLength);
        interest.Accept(InterestChange.System(change.Now, Reason) with { CorrelationId = change.CorrelationId }, InterestReplyInput.None, InterestMessageRules.AbsoluteMaximumLength);
        interest.LinkConnection((await connector.EstablishAsync(reverse, change, cancellationToken)).Id);
        events.Write(InterestEventTypes.InterestAccepted, reverse, change);
    }
}
