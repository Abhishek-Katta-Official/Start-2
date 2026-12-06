using Matrimony.Tenant.BusinessLogicServices.Mappers;
using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.DTOs.Responses;

namespace Matrimony.Tenant.BusinessLogicServices.Helpers;

public sealed class TenantDetailsReader(ITenantRecordRepository records, TenantOwnerReader owners)
{
    public async Task<TenantDetailsResponse> ReadAsync(BureauTenant tenant, CancellationToken cancellationToken)
    {
        var job = await records.FindJobAsync(tenant.Id, cancellationToken);
        var hasOwner = await owners.HasOwnerAsync(tenant.Id, cancellationToken);
        return tenant.MapToDetails(job, tenant.Status == BureauTenantStatus.Provisioning ? TenantReadiness.FindMissing(tenant, job, hasOwner) : []);
    }
}
