using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SavedSearchLoader(ISavedSearchRepository savedSearches)
{
    public async Task<SavedSearch> RequireOwnedAsync(Guid ownerUserId, Guid savedSearchId, CancellationToken cancellationToken) =>
        await savedSearches.FindAsync(savedSearchId, cancellationToken) is { } savedSearch && savedSearch.OwnerUserId == ownerUserId
            ? savedSearch
            : throw SearchErrors.SavedSearchNotFound();
}
