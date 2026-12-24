using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberBranchMover(MemberLookup lookup, MemberTransferWriter transfers, MemberChangeCommitter committer, MemberClock clock) : IMemberBranchMover
{
    public async Task MoveAsync(MemberBranchMove move, CancellationToken cancellationToken)
    {
        var member = await lookup.RequireByUserAsync(move.MemberUserId, cancellationToken);
        if (member.BranchId != move.ToBranchId) await MoveAsync(member, move, cancellationToken);
    }

    private async Task MoveAsync(MemberAccount member, MemberBranchMove move, CancellationToken cancellationToken)
    {
        member.EnsureOpen();
        BranchMoveRules.EnsureStillAt(member.BranchId, move.FromBranchId);
        await transfers.TransferBranchAsync(member, new TransferBranchRequest(move.ToBranchId, move.Reason), clock.For(move.ActorUserId), cancellationToken);
        await committer.CommitAsync(cancellationToken);
    }
}
