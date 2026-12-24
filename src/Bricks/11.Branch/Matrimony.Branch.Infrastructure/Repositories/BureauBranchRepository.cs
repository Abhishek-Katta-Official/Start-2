using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Values;
using Matrimony.Branch.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Repositories;

public sealed class BureauBranchRepository(BranchDbContext context) : IBureauBranchRepository
{
    private IQueryable<BureauBranch> AcrossTenants => context.BureauBranches.IgnoreQueryFilters().Where(branch => !branch.IsDeleted);

    public void Add(BureauBranch branch) => context.BureauBranches.Add(branch);

    public Task<BureauBranch?> FindInAnyTenantAsync(Guid id, CancellationToken cancellationToken) =>
        AcrossTenants.FirstOrDefaultAsync(branch => branch.Id == id, cancellationToken);

    public Task<BureauBranch?> FindFirstOfTenantAcrossScopesForProvisioningAsync(Guid tenantId, CancellationToken cancellationToken) =>
        AcrossTenants.Where(branch => branch.TenantId == tenantId).OrderBy(branch => branch.CreatedOn).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<BureauBranch>> ListAsync(CancellationToken cancellationToken) =>
        await context.BureauBranches.AsNoTracking().OrderBy(branch => branch.CreatedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BureauBranch>> ListActiveInAnyTenantAsync(CancellationToken cancellationToken) =>
        await AcrossTenants.AsNoTracking().Where(branch => branch.Status == BureauBranchStatus.Active).OrderBy(branch => branch.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BureauBranch>> ListInScopeAsync(BranchScopeFilter scope, CancellationToken cancellationToken) =>
        await AcrossTenants
            .AsNoTracking()
            .Where(branch => scope.IsPlatformWide || scope.TenantIds.Contains(branch.TenantId) || scope.BranchIds.Contains(branch.Id))
            .OrderBy(branch => branch.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BureauBranch>> ListInAnyTenantAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        await AcrossTenants.AsNoTracking().Where(branch => ids.Contains(branch.Id)).ToListAsync(cancellationToken);

    public Task<bool> IsCodeTakenAsync(Guid tenantId, string code, CancellationToken cancellationToken) =>
        AcrossTenants.AnyAsync(branch => branch.TenantId == tenantId && branch.Code == code, cancellationToken);

    public Task<bool> HasOtherHeadOfficeAsync(BureauBranch branch, CancellationToken cancellationToken) =>
        AcrossTenants.AnyAsync(other => other.TenantId == branch.TenantId && other.Id != branch.Id && other.Kind == BranchKind.HeadOffice && other.Status == BureauBranchStatus.Active, cancellationToken);
}
