using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Matchmaking;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class TransferWriter(BranchAccess access, IBureauBranchRepository branches, IBranchTransferRepository transfers, StaffMemberGuard members, IMemberPlacementReader placements, IMemberStatusReader statuses, BranchRecorder recorder)
{
    public async Task<BranchTransfer> PrepareAsync(Guid staffUserId, TransferOrder order, CancellationToken cancellationToken)
    {
        await access.EnsurePermissionAsync(staffUserId, BranchPermissions.RequestTransfer, cancellationToken);
        if (!await members.CoversAsync(staffUserId, order.MemberUserId, cancellationToken)) throw BranchErrors.Forbidden();
        var from = await FindOriginAsync(order.MemberUserId, cancellationToken);
        await EnsureAllowedAsync(from, order, cancellationToken);
        return Add(BranchTransfer.Request(from, order, recorder.For(staffUserId)), staffUserId);
    }

    public async Task<BranchTransfer> RequireAsync(Guid transferId, CancellationToken cancellationToken) =>
        await transfers.FindAsync(transferId, cancellationToken) ?? throw BranchErrors.TransferNotFound();

    public async Task<BranchTransfer> RequireForAnswerAsync(Guid staffUserId, Guid transferId, CancellationToken cancellationToken)
    {
        var transfer = await RequireAsync(transferId, cancellationToken);
        await access.RequireAsync(staffUserId, transfer.ToBranchId, BranchPermissions.ApproveTransfer, cancellationToken);
        return transfer;
    }

    public async Task<BranchTransfer> RequireForAcceptAsync(Guid staffUserId, Guid transferId, CancellationToken cancellationToken)
    {
        var transfer = await RequireForAnswerAsync(staffUserId, transferId, cancellationToken);
        if (transfer.IsOpen) await EnsureStillOpenAsync(transfer, cancellationToken);
        return transfer;
    }

    public async Task<BranchTransfer> RequireForCancelAsync(Guid staffUserId, Guid transferId, CancellationToken cancellationToken)
    {
        var transfer = await RequireAsync(transferId, cancellationToken);
        await access.RequireAsync(staffUserId, transfer.FromBranchId, BranchPermissions.RequestTransfer, cancellationToken);
        return transfer;
    }

    private async Task EnsureStillOpenAsync(BranchTransfer transfer, CancellationToken cancellationToken)
    {
        if (await branches.FindInAnyTenantAsync(transfer.ToBranchId, cancellationToken) is not { IsActive: true }) throw BranchErrors.Unavailable();
        TransferRules.EnsureServed(await statuses.FindStatusAsync(transfer.MemberUserId, cancellationToken));
    }

    private async Task<BureauBranch> FindOriginAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        (await placements.ReadAsync(memberUserId, cancellationToken)).BranchId is { } branchId && await branches.FindInAnyTenantAsync(branchId, cancellationToken) is { } branch
            ? branch
            : throw BranchErrors.Invalid("member_unplaced", "This member isn't at a branch yet. Choose a branch for them first.");

    private async Task EnsureAllowedAsync(BureauBranch from, TransferOrder order, CancellationToken cancellationToken)
    {
        TransferRules.EnsureServed(await statuses.FindStatusAsync(order.MemberUserId, cancellationToken));
        TransferRules.EnsureDestination(from, await branches.FindInAnyTenantAsync(order.ToBranchId, cancellationToken));
        if (await transfers.HasUnfinishedAsync(order.MemberUserId, cancellationToken)) throw BranchErrors.TransferOpen();
    }

    private BranchTransfer Add(BranchTransfer transfer, Guid staffUserId)
    {
        transfers.Add(transfer);
        recorder.Raise(BranchEventTypes.TransferRequested, transfer, recorder.For(staffUserId));
        return transfer;
    }
}
