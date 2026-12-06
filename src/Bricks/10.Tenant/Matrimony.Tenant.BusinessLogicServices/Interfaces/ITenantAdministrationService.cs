using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Interfaces;

public interface ITenantAdministrationService
{
    Task<IReadOnlyList<BureauTenantResponse>> ListAsync(Guid actorUserId, string? status, CancellationToken cancellationToken);

    Task<TenantDetailsResponse> ReadDetailsAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken);

    Task<TenantDetailsResponse> ReadCurrentAsync(Guid actorUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TenantStatusHistoryResponse>> ListHistoryAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TenantAuditEntryResponse>> ListAuditAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken);

    Task<TenantProvisioningResponse> ReadProvisioningAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken);

    Task<TenantDetailsResponse> UpdateAsync(Guid actorUserId, Guid tenantId, UpdateTenantRequest request, CancellationToken cancellationToken);
}
