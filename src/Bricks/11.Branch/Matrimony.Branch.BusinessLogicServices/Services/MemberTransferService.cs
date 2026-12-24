using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.BusinessLogicServices.Mappers;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.SharedKernel.Branches;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class MemberTransferService(IBranchTransferRepository transfers, TransferDescriber describer, BranchRecorder recorder, BranchCommitter committer) : IMemberTransferService
{
    public const int ListLimit = 20;

    public async Task<IReadOnlyList<MemberTransferResponse>> ListAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var own = await transfers.ListByMemberAsync(memberUserId, ListLimit, cancellationToken);
        var branches = await describer.ListBranchNamesAsync(own, cancellationToken);
        return own.Select(transfer => transfer.MapToMemberResponse(branches, recorder.Now)).ToList();
    }

    public async Task<IReadOnlyList<MemberTransferResponse>> RefuseAsync(Guid memberUserId, Guid transferId, CancellationToken cancellationToken)
    {
        await committer.RunAsync(() => PrepareRefusalAsync(memberUserId, transferId, cancellationToken), cancellationToken);
        return await ListAsync(memberUserId, cancellationToken);
    }

    private async Task PrepareRefusalAsync(Guid memberUserId, Guid transferId, CancellationToken cancellationToken)
    {
        var transfer = await transfers.FindAsync(transferId, cancellationToken);
        if (transfer?.MemberUserId != memberUserId) throw BranchErrors.TransferNotFound();
        var change = recorder.For(memberUserId);
        transfer.RefuseByMember(change);
        recorder.Raise(BranchEventTypes.TransferEnded, transfer, change);
    }
}
