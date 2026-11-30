using Matrimony.Interest.Domain.Entities;

namespace Matrimony.Interest.Domain.Repositories;

public interface IInterestRequestRepository
{
    Task AddAsync(InterestRequest entity, CancellationToken cancellationToken);

    Task<InterestRequest?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestRequest>> ListAsync(CancellationToken cancellationToken);
}
