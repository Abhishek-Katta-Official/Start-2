using Matrimony.Tenant.BusinessLogicServices.Helpers;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class TenantProvisioningService(
    IBureauTenantRepository tenants,
    ITenantRecordRepository records,
    TenantAccessGuard guard,
    TenantCreator creator,
    ProvisioningRunner runner,
    TenantDetailsReader details) : ITenantProvisioningService
{
    public async Task<TenantDetailsResponse> CreateAsync(Guid actorUserId, CreateTenantRequest request, CancellationToken cancellationToken)
    {
        await guard.EnsurePlatformAsync(actorUserId, TenantPermissions.Create, cancellationToken);
        var (tenant, job) = await creator.FindReplayAsync(request.IdempotencyKey, cancellationToken) ?? await creator.CreateAsync(request, actorUserId, cancellationToken);
        await runner.RunAsync(tenant, job, actorUserId, cancellationToken);
        return await details.ReadAsync(tenant, cancellationToken);
    }

    public async Task<TenantDetailsResponse> ResumeAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken)
    {
        await guard.EnsurePlatformAsync(actorUserId, TenantPermissions.Create, cancellationToken);
        var tenant = await tenants.RequireAsync(tenantId, cancellationToken);
        var job = await records.FindJobAsync(tenantId, cancellationToken) ?? throw TenantErrors.ProvisioningNotFound();
        await runner.RunAsync(tenant, job, actorUserId, cancellationToken);
        return await details.ReadAsync(tenant, cancellationToken);
    }
}
