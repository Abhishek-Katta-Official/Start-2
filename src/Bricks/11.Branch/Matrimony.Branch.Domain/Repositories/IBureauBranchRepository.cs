using Matrimony.Branch.Domain.Entities;

namespace Matrimony.Branch.Domain.Repositories;

public interface IBureauBranchRepository
{
    Task AddAsync(BureauBranch entity, CancellationToken cancellationToken);

    Task<BureauBranch?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<BureauBranch>> ListAsync(CancellationToken cancellationToken);

    Task<BureauBranch?> FindFirstOfTenantAcrossScopesForProvisioningAsync(Guid tenantId, CancellationToken cancellationToken);
}
