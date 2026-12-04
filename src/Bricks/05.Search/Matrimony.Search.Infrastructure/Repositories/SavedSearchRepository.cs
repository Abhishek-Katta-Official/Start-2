using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Search.Infrastructure.Repositories;

public sealed class SavedSearchRepository(SearchDbContext context) : ISavedSearchRepository
{
    public void Add(SavedSearch savedSearch) => context.SavedSearches.Add(savedSearch);

    public Task<SavedSearch?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.SavedSearches.FirstOrDefaultAsync(savedSearch => savedSearch.Id == id, cancellationToken);

    public async Task<IReadOnlyList<SavedSearch>> ListByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        await context.SavedSearches.AsNoTracking().Where(savedSearch => savedSearch.OwnerUserId == ownerUserId && savedSearch.Status != SavedSearchStatus.Archived).OrderByDescending(savedSearch => savedSearch.CreatedOn).ToListAsync(cancellationToken);

    public Task<int> CountOpenByOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        context.SavedSearches.CountAsync(savedSearch => savedSearch.OwnerUserId == ownerUserId && savedSearch.Status != SavedSearchStatus.Archived, cancellationToken);

    public async Task<IReadOnlyList<SavedSearch>> ListWithAlertsAsync(CancellationToken cancellationToken) =>
        await context.SavedSearches.Where(savedSearch => savedSearch.Status == SavedSearchStatus.Active && savedSearch.AlertFrequency != AlertFrequency.None).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SavedSearch>> ListAsync(CancellationToken cancellationToken) =>
        await context.SavedSearches.AsNoTracking().ToListAsync(cancellationToken);
}
