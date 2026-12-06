using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Repositories;

public sealed class BureauBranchRepository(BranchDbContext context) : IBureauBranchRepository
{
    public async Task AddAsync(BureauBranch entity, CancellationToken cancellationToken)
    {
        context.BureauBranches.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<BureauBranch?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.BureauBranches.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public Task<BureauBranch?> FindFirstOfTenantAcrossScopesForProvisioningAsync(Guid tenantId, CancellationToken cancellationToken) =>
        context.BureauBranches.IgnoreQueryFilters().Where(entity => entity.TenantId == tenantId && !entity.IsDeleted).OrderBy(entity => entity.CreatedOn).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<BureauBranch>> ListAsync(CancellationToken cancellationToken) =>
        await context.BureauBranches
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
