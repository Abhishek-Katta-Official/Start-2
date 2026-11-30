using Matrimony.Tenant.Domain.Entities;
using Matrimony.Tenant.Domain.Repositories;
using Matrimony.Tenant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Tenant.Infrastructure.Repositories;

public sealed class BureauTenantRepository(TenantDbContext context) : IBureauTenantRepository
{
    public async Task AddAsync(BureauTenant entity, CancellationToken cancellationToken)
    {
        context.BureauTenants.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<BureauTenant?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.BureauTenants.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<BureauTenant>> ListAsync(CancellationToken cancellationToken) =>
        await context.BureauTenants
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
