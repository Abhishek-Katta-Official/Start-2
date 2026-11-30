using Matrimony.Search.Domain.Entities;

namespace Matrimony.Search.Domain.Repositories;

public interface ISavedSearchRepository
{
    Task AddAsync(SavedSearch entity, CancellationToken cancellationToken);

    Task<SavedSearch?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<SavedSearch>> ListAsync(CancellationToken cancellationToken);
}
