using Matrimony.Tenant.Domain.Entities;

namespace Matrimony.Tenant.Domain.Repositories;

public interface ITenantRecordRepository
{
    void Add(TenantStatusHistory history);

    void Add(TenantAuditEntry entry);

    void Add(TenantProvisioningJob job);

    Task<IReadOnlyList<TenantStatusHistory>> ListHistoryAsync(Guid tenantId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TenantAuditEntry>> ListAuditAsync(Guid tenantId, CancellationToken cancellationToken);

    Task<TenantProvisioningJob?> FindJobAsync(Guid tenantId, CancellationToken cancellationToken);

    Task<TenantProvisioningJob?> FindJobByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken);
}
