using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class MatchmakerCandidateGuard(IBranchDirectory branches, IStaffScopeReader scopes, IPermissionReader permissions, IMatchmakerStaffRepository staff)
{
    public async Task<Guid> RequireTenantAsync(Guid branchId, Guid userId, CancellationToken cancellationToken)
    {
        var tenantId = await branches.FindTenantOfActiveBranchAsync(branchId, cancellationToken) ?? throw MatchmakerErrors.Invalid("branch_unavailable", "Open the branch before you add matchmakers to it.");
        if (!await WorksAtAsync(userId, tenantId, branchId, cancellationToken)) throw MatchmakerErrors.Invalid("not_branch_staff", "Choose someone who has the matchmaker role at this branch.");
        if (await staff.HasOpenRecordAsync(userId, cancellationToken)) throw MatchmakerErrors.RecordExists();
        return tenantId;
    }

    private async Task<bool> WorksAtAsync(Guid userId, Guid tenantId, Guid branchId, CancellationToken cancellationToken) =>
        (await scopes.ReadAsync(userId, cancellationToken)).CoversBranch(tenantId, branchId) && await permissions.HasPermissionAsync(userId, MatchmakerPermissions.WorkspaceView, cancellationToken);
}
