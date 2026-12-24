using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class DeskAccess(IPermissionReader permissions, IStaffScopeReader scopes, StaffMemberGuard members, IMatchmakerAssignmentRepository assignments)
{
    public async Task<DeskCase> OpenAsync(MatchmakerServiceActor staff, CancellationToken cancellationToken)
    {
        var assignment = await assignments.ReadActiveAsync(staff.MemberUserId, cancellationToken);
        var isMine = assignment?.MatchmakerUserId == staff.UserId && await HoldsAsync(staff.UserId, MatchmakerPermissions.WorkspaceView, cancellationToken);
        if (!isMine) await EnsurePermissionAsync(staff.UserId, MatchmakerPermissions.AssignmentView, cancellationToken);
        await EnsureCoveredAsync(staff, cancellationToken);
        return new DeskCase(assignment ?? throw MatchmakerErrors.NotFound(), isMine, isMine && await HoldsAsync(staff.UserId, MatchmakerPermissions.DelegationRecord, cancellationToken));
    }

    public async Task EnsureServingAsync(MatchmakerServiceActor staff, string permissionCode, CancellationToken cancellationToken)
    {
        await EnsureForMemberAsync(staff, permissionCode, cancellationToken);
        if (!await IsServingAsync(staff, cancellationToken)) throw MatchmakerErrors.Forbidden();
    }

    public async Task EnsureForMemberAsync(MatchmakerServiceActor staff, string permissionCode, CancellationToken cancellationToken)
    {
        await EnsurePermissionAsync(staff.UserId, permissionCode, cancellationToken);
        await EnsureCoveredAsync(staff, cancellationToken);
    }

    public async Task EnsureCanWithdrawAsync(MatchmakerServiceActor staff, CancellationToken cancellationToken) =>
        await EnsureForMemberAsync(staff, await IsServingAsync(staff, cancellationToken) ? MatchmakerPermissions.DelegationRecord : MatchmakerPermissions.AssignmentManage, cancellationToken);

    public async Task EnsureCoversAsync(Guid staffUserId, MatchmakerStaff matchmaker, CancellationToken cancellationToken)
    {
        if (!(await scopes.ReadAsync(staffUserId, cancellationToken)).CoversBranch(matchmaker.TenantId, matchmaker.BranchId)) throw MatchmakerErrors.Forbidden();
    }

    public async Task EnsurePermissionAsync(Guid staffUserId, string permissionCode, CancellationToken cancellationToken)
    {
        if (!await HoldsAsync(staffUserId, permissionCode, cancellationToken)) throw MatchmakerErrors.Forbidden();
    }

    public async Task<MatchmakerScopeFilter> ReadScopeAsync(Guid staffUserId, CancellationToken cancellationToken) =>
        MatchmakerScopeFilter.From(await scopes.ReadAsync(staffUserId, cancellationToken));

    private Task<bool> HoldsAsync(Guid staffUserId, string permissionCode, CancellationToken cancellationToken) =>
        permissions.HasPermissionAsync(staffUserId, permissionCode, cancellationToken);

    private async Task<bool> IsServingAsync(MatchmakerServiceActor staff, CancellationToken cancellationToken) =>
        (await assignments.ReadActiveAsync(staff.MemberUserId, cancellationToken))?.MatchmakerUserId == staff.UserId;

    private async Task EnsureCoveredAsync(MatchmakerServiceActor staff, CancellationToken cancellationToken)
    {
        if (!await members.CoversAsync(staff.UserId, staff.MemberUserId, cancellationToken)) throw MatchmakerErrors.Forbidden();
    }
}
