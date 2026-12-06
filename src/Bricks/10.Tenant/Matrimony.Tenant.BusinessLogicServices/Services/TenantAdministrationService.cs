using Matrimony.SharedKernel;
using Matrimony.Tenant.BusinessLogicServices.Helpers;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.BusinessLogicServices.Mappers;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Services;

public sealed class TenantAdministrationService(
    IBureauTenantRepository tenants,
    ITenantRecordRepository records,
    TenantAccessGuard guard,
    TenantDetailsReader details,
    TenantDetailsUpdater updater,
    ITenantContext tenantContext) : ITenantAdministrationService
{
    public async Task<IReadOnlyList<BureauTenantResponse>> ListAsync(Guid actorUserId, string? status, CancellationToken cancellationToken)
    {
        await guard.EnsurePlatformAsync(actorUserId, TenantPermissions.ViewPlatform, cancellationToken);
        var entities = await tenants.ListAsync(EnumReader.ReadOptional<BureauTenantStatus>(status, "Status"), cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<TenantDetailsResponse> ReadDetailsAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken)
    {
        await guard.EnsureCanViewAsync(actorUserId, tenantId, cancellationToken);
        return await details.ReadAsync(await tenants.RequireAsync(tenantId, cancellationToken), cancellationToken);
    }

    public Task<TenantDetailsResponse> ReadCurrentAsync(Guid actorUserId, CancellationToken cancellationToken) =>
        tenantContext.TenantId is { } tenantId && tenantId != Guid.Empty
            ? ReadDetailsAsync(actorUserId, tenantId, cancellationToken)
            : throw TenantErrors.NotFound();

    public async Task<IReadOnlyList<TenantStatusHistoryResponse>> ListHistoryAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken)
    {
        await guard.EnsureCanViewAsync(actorUserId, tenantId, cancellationToken);
        return (await records.ListHistoryAsync(tenantId, cancellationToken)).Select(entry => entry.MapToResponse()).ToList();
    }

    public async Task<IReadOnlyList<TenantAuditEntryResponse>> ListAuditAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken)
    {
        await guard.EnsureTenantAsync(actorUserId, tenantId, TenantPermissions.AuditView, cancellationToken);
        return (await records.ListAuditAsync(tenantId, cancellationToken)).Select(entry => entry.MapToResponse()).ToList();
    }

    public async Task<TenantProvisioningResponse> ReadProvisioningAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken)
    {
        await guard.EnsureCanViewAsync(actorUserId, tenantId, cancellationToken);
        var job = await records.FindJobAsync(tenantId, cancellationToken) ?? throw TenantErrors.ProvisioningNotFound();
        return job.MapToResponse();
    }

    public async Task<TenantDetailsResponse> UpdateAsync(Guid actorUserId, Guid tenantId, UpdateTenantRequest request, CancellationToken cancellationToken)
    {
        await guard.EnsureTenantAsync(actorUserId, tenantId, TenantPermissions.Update, cancellationToken);
        var tenant = await tenants.RequireAsync(tenantId, cancellationToken);
        await updater.UpdateAsync(tenant, request, actorUserId, cancellationToken);
        return await details.ReadAsync(tenant, cancellationToken);
    }
}
