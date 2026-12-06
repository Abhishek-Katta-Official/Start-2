using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Tenant.Infrastructure.Repositories;

public sealed class BureauTenantRepository(TenantDbContext context) : IBureauTenantRepository
{
    public void Add(BureauTenant entity) => context.BureauTenants.Add(entity);

    public Task<BureauTenant?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.BureauTenants.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken) =>
        context.BureauTenants.IgnoreQueryFilters().AnyAsync(entity => entity.Code == code, cancellationToken);

    public async Task<IReadOnlyList<BureauTenant>> ListAsync(BureauTenantStatus? status, CancellationToken cancellationToken) =>
        await context.BureauTenants
            .AsNoTracking()
            .Where(entity => status == null || entity.Status == status)
            .OrderBy(entity => entity.DisplayName)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ListIdsWithStatusAsync(IReadOnlyCollection<Guid> ids, IReadOnlyCollection<BureauTenantStatus> statuses, CancellationToken cancellationToken) =>
        await context.BureauTenants
            .AsNoTracking()
            .Where(entity => ids.Contains(entity.Id) && statuses.Contains(entity.Status))
            .Select(entity => entity.Id)
            .ToListAsync(cancellationToken);
}
