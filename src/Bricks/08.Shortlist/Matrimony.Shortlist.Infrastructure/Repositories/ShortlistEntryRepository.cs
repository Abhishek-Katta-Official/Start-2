using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistEntryRepository(ShortlistDbContext context) : IShortlistEntryRepository
{
    public async Task AddAsync(ShortlistEntry entity, CancellationToken cancellationToken)
    {
        context.ShortlistEntries.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<ShortlistEntry?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.ShortlistEntries.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ShortlistEntry>> ListAsync(CancellationToken cancellationToken) =>
        await context.ShortlistEntries
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
