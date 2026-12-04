using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestOpener(
    IInterestRequestRepository interests,
    IInterestUnitOfWork unitOfWork,
    IMemberPlacementReader placements,
    InterestReciprocator reciprocator,
    InterestEventWriter events,
    InterestAuditWriter audits,
    InterestCommitter committer)
{
    public const string SendAction = "send";

    public async Task<InterestRequest> OpenAsync(InterestActor actor, SendInterestRequest request, EffectiveInterestPolicy policy, InterestChange change, CancellationToken cancellationToken)
    {
        var opening = new InterestOpening(await unitOfWork.NextInterestNumberAsync(cancellationToken), request.ReceiverUserId, request.Message, await placements.ReadAsync(actor.MemberUserId, cancellationToken), policy, request.IdempotencyKey);
        var interest = interests.Add(InterestRequest.Send(opening, change));
        await reciprocator.LinkAsync(interest, change, cancellationToken);
        Record(interest, change);
        await committer.CommitAsync(cancellationToken);
        return interest;
    }

    private void Record(InterestRequest interest, InterestChange change)
    {
        events.Write(InterestEventTypes.InterestCreated, interest, change);
        audits.WriteIfOnBehalf(interest, SendAction, change);
    }
}
