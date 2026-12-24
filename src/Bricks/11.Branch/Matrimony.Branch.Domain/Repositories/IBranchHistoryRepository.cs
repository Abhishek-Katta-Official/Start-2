using Matrimony.Branch.Domain.Entities;

namespace Matrimony.Branch.Domain.Repositories;

public interface IBranchHistoryRepository
{
    void Add(BranchHistoryEntry entry);

    Task<IReadOnlyList<BranchHistoryEntry>> ListLatestAsync(Guid branchId, int take, CancellationToken cancellationToken);
}
