using Matrimony.Tenant.BusinessLogicServices.Helpers;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class TenantLifecycleService(IBureauTenantRepository tenants, TenantAccessGuard guard, TenantLifecycleChanger changer, TenantDetailsReader details) : ITenantLifecycleService
{
    public async Task<TenantDetailsResponse> ChangeStatusAsync(Guid actorUserId, Guid tenantId, TenantLifecycleAction action, TenantLifecycleRequest request, CancellationToken cancellationToken)
    {
        await guard.EnsurePlatformAsync(actorUserId, TenantPermissions.ForAction(action), cancellationToken);
        var tenant = await tenants.RequireAsync(tenantId, cancellationToken);
        await changer.ChangeAsync(tenant, action, request, actorUserId, cancellationToken);
        return await details.ReadAsync(tenant, cancellationToken);
    }
}
