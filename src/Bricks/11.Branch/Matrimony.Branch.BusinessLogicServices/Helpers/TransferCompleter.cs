using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel;
using Microsoft.Extensions.Logging;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class TransferCompleter(IBranchTransferRepository transfers, IMemberBranchMover mover, BranchRecorder recorder, BranchCommitter committer, ILogger<TransferCompleter> logger)
{
    public async Task CompleteAsync(Guid transferId, CancellationToken cancellationToken)
    {
        if (await transfers.FindAsync(transferId, cancellationToken) is not { Status: BranchTransferStatus.Accepted } transfer) return;
        var refusal = await TryMoveAsync(transfer, cancellationToken);
        await committer.RunAsync(() => PrepareAsync(transferId, refusal, cancellationToken), cancellationToken);
    }

    public async Task TryCompleteAsync(Guid transferId, CancellationToken cancellationToken)
    {
        try
        {
            await CompleteAsync(transferId, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogWarning(exception, "The accepted move {TransferId} is not finished yet and will be tried again.", transferId);
        }
    }

    private async Task<string?> TryMoveAsync(BranchTransfer transfer, CancellationToken cancellationToken)
    {
        try
        {
            await mover.MoveAsync(new MemberBranchMove(transfer.MemberUserId, transfer.FromBranchId, transfer.ToBranchId, transfer.DecidedByUserId ?? transfer.RequestedByUserId, transfer.Reason), cancellationToken);
            return null;
        }
        catch (BusinessRuleException refusal)
        {
            return refusal.Message;
        }
    }

    private async Task PrepareAsync(Guid transferId, string? refusal, CancellationToken cancellationToken)
    {
        var transfer = await transfers.FindAsync(transferId, cancellationToken) ?? throw BranchErrors.TransferNotFound();
        var isChanged = refusal is null ? transfer.Complete(recorder.Now) : transfer.Fail(refusal);
        if (isChanged) recorder.Raise(refusal is null ? BranchEventTypes.TransferCompleted : BranchEventTypes.TransferEnded, transfer, recorder.For(transfer.DecidedByUserId));
    }
}
