using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;

namespace Matrimony.Search.Tests.Fakes;

public sealed class FakeSavedSearchRepository(params SavedSearch[] savedSearches) : ISavedSearchRepository
{
    public void Add(SavedSearch savedSearch) => throw new NotSupportedException();

    public Task<SavedSearch?> FindAsync(Guid id, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<SavedSearch>> ListByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<int> CountOpenByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) => throw new NotSupportedException();

    public Task<IReadOnlyList<SavedSearch>> ListWithAlertsAsync(CancellationToken cancellationToken) => ListAsync(cancellationToken);

    public Task<IReadOnlyList<SavedSearch>> ListAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<SavedSearch>>(savedSearches);
}
