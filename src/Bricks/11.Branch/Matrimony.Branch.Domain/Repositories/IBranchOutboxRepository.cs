using Matrimony.Branch.Domain.Entities;

namespace Matrimony.Branch.Domain.Repositories;

public interface IBranchOutboxRepository
{
    void Add(BranchOutboxMessage message);

    Task<IReadOnlyList<BranchOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
