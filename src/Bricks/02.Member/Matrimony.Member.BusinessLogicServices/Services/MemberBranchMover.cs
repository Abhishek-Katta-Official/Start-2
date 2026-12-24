using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberBranchMover(MemberLookup lookup, MemberTransferWriter transfers, IMemberUnitOfWork unitOfWork, MemberChangeCommitter committer, MemberClock clock) : IMemberBranchMover
{
    public async Task MoveAsync(MemberBranchMove move, CancellationToken cancellationToken)
    {
        unitOfWork.Reset();
        var member = await lookup.RequireByUserAsync(move.MemberUserId, cancellationToken);
        if (member.BranchId != move.ToBranchId) await MoveAsync(member, move, cancellationToken);
    }

    private async Task MoveAsync(MemberAccount member, MemberBranchMove move, CancellationToken cancellationToken)
    {
        member.EnsureOpen();
        BranchMoveRules.EnsureStillAt(member.BranchId, move.FromBranchId);
        await transfers.TransferBranchAsync(member, new TransferBranchRequest(move.ToBranchId, move.Reason), clock.For(move.ActorUserId), cancellationToken);
        await SaveAsync(cancellationToken);
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await committer.CommitAsync(cancellationToken);
        }
        catch (BusinessRuleException conflict)
        {
            throw new MemberBranchMoveBusyException(conflict);
        }
    }
}
