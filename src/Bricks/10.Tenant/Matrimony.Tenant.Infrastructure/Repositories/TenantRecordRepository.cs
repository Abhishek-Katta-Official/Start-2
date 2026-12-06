using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Tenant.Infrastructure.Repositories;

public sealed class TenantRecordRepository(TenantDbContext context) : ITenantRecordRepository
{
    public void Add(TenantStatusHistory history) => context.TenantStatusHistory.Add(history);

    public void Add(TenantAuditEntry entry) => context.TenantAuditEntries.Add(entry);

    public void Add(TenantProvisioningJob job) => context.TenantProvisioningJobs.Add(job);

    public async Task<IReadOnlyList<TenantStatusHistory>> ListHistoryAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await context.TenantStatusHistory.AsNoTracking().Where(entry => entry.TenantId == tenantId).OrderByDescending(entry => entry.ChangedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TenantAuditEntry>> ListAuditAsync(Guid tenantId, CancellationToken cancellationToken) =>
        await context.TenantAuditEntries.AsNoTracking().Where(entry => entry.TenantId == tenantId).OrderByDescending(entry => entry.OccurredOn).Take(200).ToListAsync(cancellationToken);

    public Task<TenantProvisioningJob?> FindJobAsync(Guid tenantId, CancellationToken cancellationToken) =>
        context.TenantProvisioningJobs.OrderByDescending(job => job.StartedOn).FirstOrDefaultAsync(job => job.TenantId == tenantId, cancellationToken);

    public Task<TenantProvisioningJob?> FindJobByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken) =>
        context.TenantProvisioningJobs.FirstOrDefaultAsync(job => job.IdempotencyKey == idempotencyKey, cancellationToken);
}
