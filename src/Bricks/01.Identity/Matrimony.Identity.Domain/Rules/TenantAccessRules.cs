namespace Matrimony.Identity.Domain.Rules;

public static class TenantAccessRules
{
    public static bool IsBlocked(bool isPlatformWide, IReadOnlyCollection<Guid> tenantIds, IReadOnlyCollection<Guid> operationalTenantIds) =>
        !isPlatformWide && tenantIds.Count > 0 && !tenantIds.Any(operationalTenantIds.Contains);
}
