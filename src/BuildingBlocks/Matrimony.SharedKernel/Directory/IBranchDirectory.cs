namespace Matrimony.SharedKernel.Directory;

public interface IBranchDirectory
{
    Task<Guid?> FindTenantOfActiveBranchAsync(Guid branchId, CancellationToken cancellationToken);
}
