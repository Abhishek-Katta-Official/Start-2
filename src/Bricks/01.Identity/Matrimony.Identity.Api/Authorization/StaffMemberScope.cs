using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Members;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Identity.Api.Authorization;

public static class StaffMemberScope
{
    public static async Task<bool> HasScopedPermissionAsync(IServiceProvider services, Guid actorUserId, Guid memberUserId, string permissionCode)
    {
        if (!await services.GetRequiredService<IPermissionReader>().HasPermissionAsync(actorUserId, permissionCode, CancellationToken.None)) return false;
        var scope = await services.GetRequiredService<IStaffScopeReader>().ReadAsync(actorUserId, CancellationToken.None);
        var placement = scope.IsPlatformWide || services.GetService<IMemberPlacementReader>() is not { } reader ? MemberPlacement.None : await reader.ReadAsync(memberUserId, CancellationToken.None);
        return scope.IsPlatformWide || (placement.TenantId is { } tenantId && scope.CoversBranch(tenantId, placement.BranchId)) || (placement.BranchId is { } branchId && scope.BranchIds.Contains(branchId));
    }
}
