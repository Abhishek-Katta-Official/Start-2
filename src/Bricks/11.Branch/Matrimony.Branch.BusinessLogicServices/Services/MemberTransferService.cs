using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.BusinessLogicServices.Mappers;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class MemberTransferService(IMemberAccessReader memberAccess, IBranchTransferRepository transfers, TransferDescriber describer, BranchRecorder recorder, BranchCommitter committer) : IMemberTransferService
{
    public const int ListLimit = 20;

    public async Task<IReadOnlyList<MemberTransferResponse>> ListAsync(Guid actorUserId, Guid memberUserId, CancellationToken cancellationToken)
    {
        await EnsureAllowedAsync(actorUserId, memberUserId, cancellationToken);
        var own = await transfers.ListByMemberAsync(memberUserId, ListLimit, cancellationToken);
        var branches = await describer.ListBranchNamesAsync(own, cancellationToken);
        return own.Select(transfer => transfer.MapToMemberResponse(branches, recorder.Now)).ToList();
    }

    public async Task<IReadOnlyList<MemberTransferResponse>> RefuseAsync(Guid actorUserId, Guid memberUserId, Guid transferId, CancellationToken cancellationToken)
    {
        await EnsureAllowedAsync(actorUserId, memberUserId, cancellationToken);
        await committer.RunAsync(() => PrepareRefusalAsync(actorUserId, memberUserId, transferId, cancellationToken), cancellationToken);
        return await ListAsync(actorUserId, memberUserId, cancellationToken);
    }

    private async Task EnsureAllowedAsync(Guid actorUserId, Guid memberUserId, CancellationToken cancellationToken)
    {
        if (!await memberAccess.CanActForAsync(actorUserId, memberUserId, MemberAccessArea.Communication, cancellationToken)) throw BranchErrors.Forbidden();
    }

    private async Task PrepareRefusalAsync(Guid actorUserId, Guid memberUserId, Guid transferId, CancellationToken cancellationToken)
    {
        var transfer = await transfers.FindAsync(transferId, cancellationToken);
        if (transfer?.MemberUserId != memberUserId) throw BranchErrors.TransferNotFound();
        var change = recorder.For(actorUserId);
        transfer.RefuseByMember(change);
        recorder.Raise(BranchEventTypes.TransferEnded, transfer, change);
    }
}
