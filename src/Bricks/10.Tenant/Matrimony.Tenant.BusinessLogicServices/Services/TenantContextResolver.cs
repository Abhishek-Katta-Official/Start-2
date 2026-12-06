using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Tenancy;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class TenantContextResolver(IStaffScopeReader scopes, ITenantStatusReader statuses) : ITenantContextResolver
{
    public async Task<TenantResolution> ResolveAsync(Guid userId, bool isStaff, Guid? requestedTenantId, CancellationToken cancellationToken)
    {
        if (!isStaff && requestedTenantId is null) return TenantResolution.Platform;
        var scope = await scopes.ReadAsync(userId, cancellationToken);
        var selected = TenantScopeRules.Select(scope, isStaff, requestedTenantId);
        return selected.TenantId is { } tenantId
            ? TenantScopeRules.ApplyStatus(selected, (await statuses.ListOperationalTenantIdsAsync([tenantId], cancellationToken)).Count > 0, scope.IsPlatformWide)
            : selected;
    }
}
