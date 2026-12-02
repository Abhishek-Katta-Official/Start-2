using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceStaffScope(IPermissionReader permissions, IStaffScopeReader scopes, IMemberPlacementReader placements)
{
    public async Task<bool> HasScopedPermissionAsync(Guid staffUserId, Guid memberUserId, string permissionCode, CancellationToken cancellationToken) =>
        await permissions.HasPermissionAsync(staffUserId, permissionCode, cancellationToken) && await CoversAsync(staffUserId, memberUserId, cancellationToken);

    public Task<bool> HasPermissionAsync(Guid staffUserId, string permissionCode, CancellationToken cancellationToken) =>
        permissions.HasPermissionAsync(staffUserId, permissionCode, cancellationToken);

    public async Task<bool> CoversAsync(Guid staffUserId, Guid memberUserId, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(staffUserId, cancellationToken);
        var placement = scope.IsPlatformWide ? MemberPlacement.None : await placements.ReadAsync(memberUserId, cancellationToken);
        return scope.IsPlatformWide || (placement.TenantId is { } tenantId && scope.CoversBranch(tenantId, placement.BranchId));
    }

    public Task<StaffScope> ReadScopeAsync(Guid staffUserId, CancellationToken cancellationToken) => scopes.ReadAsync(staffUserId, cancellationToken);
}
