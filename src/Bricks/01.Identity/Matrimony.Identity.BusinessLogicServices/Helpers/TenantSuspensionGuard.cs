using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Repositories;
using Matrimony.Identity.Domain.Rules;
using Matrimony.SharedKernel.Tenancy;

namespace Matrimony.Identity.BusinessLogicServices.Helpers;

public sealed class TenantSuspensionGuard(IAccessControlRepository access, ITenantStatusReader tenants, TimeProvider timeProvider)
{
    public async Task<bool> IsBlockedAsync(Guid userId, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var assignments = (await access.ListAssignmentsAsync(userId, cancellationToken)).Where(item => item.IsEffective(now)).ToList();
        var tenantAccess = (await access.ListTenantAccessAsync(userId, cancellationToken)).Where(item => item.IsEffective(now)).Select(item => (Guid?)item.TenantId);
        var tenantIds = assignments.Select(item => item.TenantId).Concat(tenantAccess).OfType<Guid>().Distinct().ToList();
        var isPlatformWide = assignments.Any(item => item.ScopeType == RoleScope.Platform);
        return TenantAccessRules.IsBlocked(isPlatformWide, tenantIds, isPlatformWide || tenantIds.Count == 0 ? [] : await tenants.ListOperationalTenantIdsAsync(tenantIds, cancellationToken));
    }

    public async Task EnsureNotBlockedAsync(Guid userId, CancellationToken cancellationToken)
    {
        if (await IsBlockedAsync(userId, cancellationToken)) throw IdentityErrors.TenantSuspended();
    }
}
