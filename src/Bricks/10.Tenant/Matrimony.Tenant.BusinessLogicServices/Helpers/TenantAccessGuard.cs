using Matrimony.SharedKernel.Authorization;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class TenantAccessGuard(IPermissionReader permissions, IStaffScopeReader scopes)
{
    public async Task EnsurePlatformAsync(Guid actorUserId, string permissionCode, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(actorUserId, cancellationToken);
        if (!scope.IsPlatformWide || !await permissions.HasPermissionAsync(actorUserId, permissionCode, cancellationToken)) throw TenantErrors.Forbidden();
    }

    public async Task EnsureTenantAsync(Guid actorUserId, Guid tenantId, string permissionCode, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(actorUserId, cancellationToken);
        if (!TenantScopeRules.Covers(scope, tenantId) || !await permissions.HasPermissionAsync(actorUserId, permissionCode, cancellationToken)) throw TenantErrors.Forbidden();
    }

    public async Task EnsureCanViewAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(actorUserId, cancellationToken);
        var permissionCode = scope.IsPlatformWide ? TenantPermissions.ViewPlatform : TenantPermissions.ViewOwn;
        if (!TenantScopeRules.Covers(scope, tenantId) || !await permissions.HasPermissionAsync(actorUserId, permissionCode, cancellationToken)) throw TenantErrors.Forbidden();
    }
}
