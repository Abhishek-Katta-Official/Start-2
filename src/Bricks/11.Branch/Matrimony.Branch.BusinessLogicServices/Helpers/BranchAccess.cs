using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Branch.BusinessLogicServices.Helpers;

public sealed class BranchAccess(IPermissionReader permissions, IStaffScopeReader scopes, IBureauBranchRepository branches)
{
    public Task<bool> HoldsAsync(Guid staffUserId, string permissionCode, CancellationToken cancellationToken) =>
        permissions.HasPermissionAsync(staffUserId, permissionCode, cancellationToken);

    public Task<StaffScope> ReadScopeAsync(Guid staffUserId, CancellationToken cancellationToken) =>
        scopes.ReadAsync(staffUserId, cancellationToken);

    public async Task EnsurePermissionAsync(Guid staffUserId, string permissionCode, CancellationToken cancellationToken)
    {
        if (!await HoldsAsync(staffUserId, permissionCode, cancellationToken)) throw BranchErrors.Forbidden();
    }

    public async Task<BureauBranch> RequireAsync(Guid staffUserId, Guid branchId, string permissionCode, CancellationToken cancellationToken)
    {
        await EnsurePermissionAsync(staffUserId, permissionCode, cancellationToken);
        var branch = await branches.FindInAnyTenantAsync(branchId, cancellationToken) ?? throw BranchErrors.NotFound();
        if (!(await ReadScopeAsync(staffUserId, cancellationToken)).CoversBranch(branch.TenantId, branch.Id)) throw BranchErrors.Forbidden();
        return branch;
    }

    public async Task<Guid> RequireTenantAsync(Guid staffUserId, Guid? tenantId, CancellationToken cancellationToken)
    {
        await EnsurePermissionAsync(staffUserId, BranchPermissions.Create, cancellationToken);
        var scope = await ReadScopeAsync(staffUserId, cancellationToken);
        var tenant = tenantId ?? scope.DefaultTenantId ?? throw BranchErrors.Invalid("tenant_required", "Choose the bureau this branch belongs to.");
        return scope.CoversTenant(tenant) ? tenant : throw BranchErrors.Forbidden();
    }

    public async Task<BranchRights> ReadRightsAsync(Guid staffUserId, BureauBranch branch, CancellationToken cancellationToken)
    {
        var actions = new List<BranchAction>();
        foreach (var action in BranchLifecycle.ListActions(branch.Status))
            if (await HoldsAsync(staffUserId, BranchPermissions.For(action), cancellationToken)) actions.Add(action);
        return new BranchRights(actions, branch.Status != BureauBranchStatus.Closed && await HoldsAsync(staffUserId, BranchPermissions.Update, cancellationToken));
    }
}
