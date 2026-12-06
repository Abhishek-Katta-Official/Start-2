using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Tenancy;

namespace Matrimony.Tenant.Domain.Rules;

public static class TenantScopeRules
{
    public const string ForbiddenCode = "tenant.forbidden";

    public const string SuspendedCode = "tenant.suspended";

    public static bool Covers(StaffScope scope, Guid tenantId) =>
        scope.IsPlatformWide || scope.TenantIds.Contains(tenantId) || scope.DefaultTenantId == tenantId;

    public static Guid? FindDefaultTenant(StaffScope scope) => scope.DefaultTenantId ?? scope.TenantIds.Select(id => (Guid?)id).FirstOrDefault();

    public static TenantResolution Select(StaffScope scope, bool isStaff, Guid? requestedTenantId) =>
        requestedTenantId is { } requested ? (Covers(scope, requested) ? TenantResolution.For(requested) : TenantResolution.Refused(ForbiddenCode))
        : scope.IsPlatformWide ? TenantResolution.Platform
        : FindDefaultTenant(scope) is { } tenantId ? TenantResolution.For(tenantId)
        : isStaff ? TenantResolution.NoTenant
        : TenantResolution.Platform;

    public static TenantResolution ApplyStatus(TenantResolution resolution, bool isOperational, bool isPlatformWide) =>
        resolution.Kind == TenantScopeKind.Tenant && !isOperational && !isPlatformWide ? TenantResolution.Refused(SuspendedCode) : resolution;
}
