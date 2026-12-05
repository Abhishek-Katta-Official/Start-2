using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestSafetyEnforcer(
    IMemberBlockReader blocks,
    IInterestRequestRepository interests,
    IInterestConnectionRepository connections,
    InterestEventWriter events,
    InterestAuditWriter audits,
    InterestCommitter committer,
    InterestClock clock)
{
    public const string BlockReason = "A safety restriction applies to this pair.";

    public async Task EnforceForMemberAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var blocked = await blocks.ListBlockedRelationsAsync(memberUserId, cancellationToken);
        if (blocked.Count == 0) return;
        await BlockAllAsync(memberUserId, blocked, clock.Change(null, BlockReason), cancellationToken);
        await committer.CommitAsync(cancellationToken);
    }

    private async Task BlockAllAsync(Guid memberUserId, IReadOnlyList<Guid> blocked, InterestChange change, CancellationToken cancellationToken)
    {
        (await interests.ListOpenInvolvingAsync(memberUserId, blocked, cancellationToken)).ToList().ForEach(interest => BlockRequest(interest, change));
        (await connections.ListForMemberAsync(memberUserId, cancellationToken)).Where(connection => blocked.Contains(connection.OtherMember(memberUserId))).ToList().ForEach(connection => BlockConnection(connection, change));
    }

    public bool BlockRequest(InterestRequest interest, InterestChange change)
    {
        var isBlocked = interest.BlockIfOpen(change);
        if (isBlocked) events.Write(InterestEventTypes.InterestBlocked, interest, change);
        return isBlocked;
    }

    public bool BlockConnection(InterestConnection connection, InterestChange change)
    {
        if (!connection.BlockIfOpen(change.Now)) return false;
        events.WriteConnection(InterestEventTypes.InterestConnectionClosed, connection, change);
        audits.Write(new InterestAuditEntry(InterestAuditActions.ConnectionBlocked, connection.EstablishedByInterestId, connection.Id, Reason: BlockReason), change);
        return true;
    }
}
