using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Interfaces;

public interface ITenantLifecycleService
{
    Task<TenantDetailsResponse> ChangeStatusAsync(Guid actorUserId, Guid tenantId, TenantLifecycleAction action, TenantLifecycleRequest request, CancellationToken cancellationToken);
}
