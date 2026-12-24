namespace Matrimony.Branch.Domain.Repositories;

public interface IBranchUnitOfWork
{
    Task<int?> TrySaveChangesAsync(CancellationToken cancellationToken);

    void Reset();
}
