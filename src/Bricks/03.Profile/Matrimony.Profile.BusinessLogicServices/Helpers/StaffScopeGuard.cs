using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class StaffScopeGuard(IPermissionReader permissions, IStaffScopeReader scopes, IMemberPlacementReader placements)
{
    public async Task<bool> HasScopedPermissionAsync(Guid staffUserId, Guid memberUserId, string permissionCode, CancellationToken cancellationToken)
    {
        if (!await permissions.HasPermissionAsync(staffUserId, permissionCode, cancellationToken)) return false;
        var scope = await scopes.ReadAsync(staffUserId, cancellationToken);
        var placement = scope.IsPlatformWide ? MemberPlacement.None : await placements.ReadAsync(memberUserId, cancellationToken);
        return scope.IsPlatformWide || (placement.TenantId is { } tenantId && scope.CoversBranch(tenantId, placement.BranchId));
    }

    public Task<bool> HasPermissionAsync(Guid staffUserId, string permissionCode, CancellationToken cancellationToken) =>
        permissions.HasPermissionAsync(staffUserId, permissionCode, cancellationToken);
}
