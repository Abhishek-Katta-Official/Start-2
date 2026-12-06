using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Interfaces;

public interface ITenantProvisioningService
{
    Task<TenantDetailsResponse> CreateAsync(Guid actorUserId, CreateTenantRequest request, CancellationToken cancellationToken);

    Task<TenantDetailsResponse> ResumeAsync(Guid actorUserId, Guid tenantId, CancellationToken cancellationToken);
}
