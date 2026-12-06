namespace Matrimony.SharedKernel.Tenancy;

public interface IBranchProvisioner
{
    Task<Guid> EnsureDefaultBranchAsync(Guid tenantId, string branchName, string city, CancellationToken cancellationToken);
}
