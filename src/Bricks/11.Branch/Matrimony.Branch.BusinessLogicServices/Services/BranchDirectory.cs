using Matrimony.Branch.Domain.Repositories;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchDirectory(IBureauBranchRepository repository) : IBranchDirectory
{
    public async Task<Guid?> FindTenantOfActiveBranchAsync(Guid branchId, CancellationToken cancellationToken) =>
        await repository.FindAsync(branchId, cancellationToken) is { IsActive: true } branch ? branch.TenantId : null;
}
