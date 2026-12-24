using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.Domain.Entities;
using Matrimony.Branch.Domain.Repositories;
using Matrimony.Branch.Domain.Rules;
using Matrimony.SharedKernel.Tenancy;

namespace Matrimony.Branch.BusinessLogicServices.Services;

public sealed class BranchProvisioner(IBureauBranchRepository repository, BranchRecorder recorder, BranchCommitter committer) : IBranchProvisioner
{
    public async Task<Guid> EnsureDefaultBranchAsync(Guid tenantId, string branchName, string city, CancellationToken cancellationToken)
    {
        var branchId = Guid.Empty;
        await committer.RunAsync(async () => branchId = (await PrepareAsync(tenantId, branchName, city, cancellationToken)).Id, cancellationToken);
        return branchId;
    }

    private async Task<BureauBranch> PrepareAsync(Guid tenantId, string branchName, string city, CancellationToken cancellationToken)
    {
        if (await repository.FindFirstOfTenantAcrossScopesForProvisioningAsync(tenantId, cancellationToken) is { } existing) return existing;
        var branch = BureauBranch.OpenDefault(tenantId, branchName, city, recorder.Now);
        repository.Add(branch);
        recorder.Record(branch, BranchHistoryActions.Created, recorder.For(null));
        return branch;
    }
}
