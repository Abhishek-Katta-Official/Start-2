using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.SharedKernel.Tenancy;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchProvisioner(IBureauBranchRepository repository) : IBranchProvisioner
{
    public async Task<Guid> EnsureDefaultBranchAsync(Guid tenantId, string branchName, string city, CancellationToken cancellationToken)
    {
        var existing = await repository.FindFirstOfTenantAcrossScopesForProvisioningAsync(tenantId, cancellationToken);
        var branch = existing ?? BureauBranch.OpenDefault(tenantId, branchName, city);
        if (existing is null) await repository.AddAsync(branch, cancellationToken);
        return branch.Id;
    }
}
