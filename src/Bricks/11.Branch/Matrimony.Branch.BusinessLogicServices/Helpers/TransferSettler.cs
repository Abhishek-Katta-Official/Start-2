using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class TransferSettler(IBranchTransferRepository transfers, IMemberPlacementReader placements, IMemberStatusReader statuses, BranchRecorder recorder, BranchCommitter committer)
{
    public const string MemberMoved = "The member is at another branch now.";
    public const string MemberLeft = "This membership has ended.";

    public async Task SettleAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var (placement, status) = (await placements.ReadAsync(memberUserId, cancellationToken), await statuses.FindStatusAsync(memberUserId, cancellationToken));
        await committer.RunAsync(() => WithdrawAsync(memberUserId, transfer => FindReason(transfer, placement, status), cancellationToken), cancellationToken);
    }

    public Task ForgetAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        committer.RunAsync(() => WithdrawAndForgetAsync(memberUserId, cancellationToken), cancellationToken);

    private static string? FindReason(BranchTransfer transfer, MemberPlacement placement, string? status) =>
        MemberStatusRules.IsEnded(status) ? MemberLeft : placement.BranchId != transfer.FromBranchId ? MemberMoved : null;

    private async Task WithdrawAsync(Guid memberUserId, Func<BranchTransfer, string?> findReason, CancellationToken cancellationToken)
    {
        foreach (var transfer in await transfers.ListEditableByMemberAsync(memberUserId, cancellationToken))
        {
            if (findReason(transfer) is { } reason) transfer.Withdraw(recorder.Now, reason);
        }
    }

    private async Task WithdrawAndForgetAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        await WithdrawAsync(memberUserId, _ => MemberLeft, cancellationToken);
        foreach (var transfer in await transfers.ListEditableByMemberAsync(memberUserId, cancellationToken)) transfer.Forget();
    }
}
