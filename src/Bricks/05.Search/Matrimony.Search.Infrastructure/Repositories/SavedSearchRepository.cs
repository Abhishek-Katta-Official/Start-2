using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Search.Infrastructure.Repositories;

public sealed class SavedSearchRepository(SearchDbContext context) : ISavedSearchRepository
{
    public async Task AddAsync(SavedSearch entity, CancellationToken cancellationToken)
    {
        context.SavedSearches.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<SavedSearch?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.SavedSearches.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<SavedSearch>> ListAsync(CancellationToken cancellationToken) =>
        await context.SavedSearches
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
