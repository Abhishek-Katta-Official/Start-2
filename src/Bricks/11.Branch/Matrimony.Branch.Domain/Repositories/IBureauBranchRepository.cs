using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Values;

namespace Matrimony.Branch.Domain.Repositories;

public interface IBureauBranchRepository
{
    void Add(BureauBranch branch);

    Task<BureauBranch?> FindInAnyTenantAsync(Guid id, CancellationToken cancellationToken);

    Task<BureauBranch?> FindFirstOfTenantAcrossScopesForProvisioningAsync(Guid tenantId, CancellationToken cancellationToken);

    Task<IReadOnlyList<BureauBranch>> ListAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<BureauBranch>> ListActiveInAnyTenantAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<BureauBranch>> ListInScopeAsync(BranchScopeFilter scope, CancellationToken cancellationToken);

    Task<IReadOnlyList<BureauBranch>> ListInAnyTenantAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    Task<bool> IsCodeTakenAsync(Guid tenantId, string code, CancellationToken cancellationToken);

    Task<bool> HasOtherHeadOfficeAsync(BureauBranch branch, CancellationToken cancellationToken);
}
