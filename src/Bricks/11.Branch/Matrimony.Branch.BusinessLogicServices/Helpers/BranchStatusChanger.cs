using Matrimony.Branch.DTOs.Requests;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class BranchStatusChanger(BranchAccess access, IBureauBranchRepository branches, ITenantDirectory tenants, BranchWorkReader work, BranchRecorder recorder)
{
    private static readonly IReadOnlyDictionary<BranchAction, string> EventTypes = new Dictionary<BranchAction, string>
    {
        [BranchAction.Activate] = BranchEventTypes.BranchActivated,
        [BranchAction.Suspend] = BranchEventTypes.BranchSuspended,
        [BranchAction.Close] = BranchEventTypes.BranchClosed,
    };

    public async Task PrepareAsync(Guid staffUserId, Guid branchId, BranchAction action, ChangeBranchStatusRequest request, CancellationToken cancellationToken)
    {
        var branch = await access.RequireAsync(staffUserId, branchId, BranchPermissions.For(action), cancellationToken);
        branch.EnsureRevision(request.ExpectedRevision);
        var change = recorder.For(staffUserId, ReadReason(action, request.Reason));
        branch.Apply(action, change.Now);
        await EnsureAllowedAsync(branch, action, cancellationToken);
        Record(branch, action, change);
    }

    public async Task EnsureBureauIsActiveAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        if (!await tenants.IsActiveTenantAsync(tenantId, cancellationToken)) throw BranchErrors.Invalid("tenant_not_active", "Choose an active bureau. Branches of other bureaus can't be added or opened.");
    }

    public async Task EnsureOneHeadOfficeAsync(BureauBranch branch, CancellationToken cancellationToken)
    {
        if (branch is { IsActive: true, Kind: BranchKind.HeadOffice } && await branches.HasOtherHeadOfficeAsync(branch, cancellationToken)) throw BranchErrors.HeadOfficeTaken();
    }

    private async Task EnsureAllowedAsync(BureauBranch branch, BranchAction action, CancellationToken cancellationToken)
    {
        if (action == BranchAction.Close) await work.EnsureNoneAsync(branch.Id, cancellationToken);
        if (action == BranchAction.Activate) await EnsureCanOpenAsync(branch, cancellationToken);
    }

    private async Task EnsureCanOpenAsync(BureauBranch branch, CancellationToken cancellationToken)
    {
        await EnsureBureauIsActiveAsync(branch.TenantId, cancellationToken);
        await EnsureOneHeadOfficeAsync(branch, cancellationToken);
    }

    private void Record(BureauBranch branch, BranchAction action, BranchChange change)
    {
        recorder.Record(branch, BranchHistoryActions.For(action), change);
        recorder.Raise(EventTypes[action], branch, change);
    }

    private static string? ReadReason(BranchAction action, string? reason) =>
        BranchLifecycle.NeedsReason(action) ? BranchText.RequireReason(reason) : BranchText.ReadNote(reason);
}
