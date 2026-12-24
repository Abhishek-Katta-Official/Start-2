using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.BusinessLogicServices.Mappers;
using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchTransferService(BranchAccess access, IBranchTransferRepository transfers, TransferWriter writer, TransferCompleter completer, TransferDescriber describer, BranchRecorder recorder, BranchCommitter committer) : IBranchTransferService
{
    public const int ListLimit = 200;

    public async Task<IReadOnlyList<BranchTransferResponse>> ListAsync(Guid staffUserId, bool isUnfinishedOnly, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, BranchPermissions.View, cancellationToken);
        var scope = BranchScopeFilter.From(await access.ReadScopeAsync(staffUserId, cancellationToken));
        return await describer.DescribeAsync(staffUserId, await transfers.ListInScopeAsync(scope, isUnfinishedOnly, ListLimit, cancellationToken), cancellationToken);
    }

    public async Task<BranchTransferResponse> RequestAsync(Guid staffUserId, RequestTransferRequest request, CancellationToken cancellationToken)
    {
        var transferId = Guid.Empty;
        await committer.RunAsync(async () => transferId = (await writer.PrepareAsync(staffUserId, request.MapToOrder(), cancellationToken)).Id, cancellationToken);
        return await ReadAsync(staffUserId, transferId, cancellationToken);
    }

    public async Task<BranchTransferResponse> AcceptAsync(Guid staffUserId, Guid transferId, AnswerTransferRequest request, CancellationToken cancellationToken)
    {
        await committer.RunAsync(async () => (await writer.RequireForAcceptAsync(staffUserId, transferId, cancellationToken)).Accept(recorder.For(staffUserId, BranchText.ReadNote(request.Note))), cancellationToken);
        await completer.TryCompleteAsync(transferId, cancellationToken);
        return await ReadAsync(staffUserId, transferId, cancellationToken);
    }

    public async Task<BranchTransferResponse> DeclineAsync(Guid staffUserId, Guid transferId, AnswerTransferRequest request, CancellationToken cancellationToken)
    {
        var change = recorder.For(staffUserId, BranchText.RequireReason(request.Note));
        await committer.RunAsync(async () => End(await writer.RequireForAnswerAsync(staffUserId, transferId, cancellationToken), transfer => transfer.Decline(change), change), cancellationToken);
        return await ReadAsync(staffUserId, transferId, cancellationToken);
    }

    public async Task<BranchTransferResponse> CancelAsync(Guid staffUserId, Guid transferId, CancellationToken cancellationToken)
    {
        var change = recorder.For(staffUserId);
        await committer.RunAsync(async () => End(await writer.RequireForCancelAsync(staffUserId, transferId, cancellationToken), transfer => transfer.Cancel(change), change), cancellationToken);
        return await ReadAsync(staffUserId, transferId, cancellationToken);
    }

    private void End(BranchTransfer transfer, Action<BranchTransfer> answer, BranchChange change)
    {
        answer(transfer);
        recorder.Raise(BranchEventTypes.TransferEnded, transfer, change);
    }

    private async Task<BranchTransferResponse> ReadAsync(Guid staffUserId, Guid transferId, CancellationToken cancellationToken) =>
        (await describer.DescribeAsync(staffUserId, [await writer.RequireAsync(transferId, cancellationToken)], cancellationToken)).Single();
}
