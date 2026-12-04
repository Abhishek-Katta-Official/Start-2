using Matrimony.Search.Domain.Entities;

namespace Matrimony.Search.Domain.Repositories;

public interface ISavedSearchRepository
{
    void Add(SavedSearch savedSearch);

    Task<SavedSearch?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<SavedSearch>> ListByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<int> CountOpenByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SavedSearch>> ListWithAlertsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<SavedSearch>> ListAsync(CancellationToken cancellationToken);
}
