using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistItemTagRepository(ShortlistDbContext context) : IShortlistItemTagRepository
{
    public ShortlistItemTag Add(ShortlistItemTag assignment) => context.ShortlistItemTags.Add(assignment).Entity;

    public void Remove(ShortlistItemTag assignment) => context.ShortlistItemTags.Remove(assignment);

    public Task<ShortlistItemTag?> FindAsync(Guid entryId, Guid tagId, CancellationToken cancellationToken) =>
        context.ShortlistItemTags.FirstOrDefaultAsync(assignment => assignment.ShortlistEntryId == entryId && assignment.TagId == tagId, cancellationToken);

    public async Task<IReadOnlyList<ShortlistItemTag>> ListForEntriesAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken) =>
        await context.ShortlistItemTags.AsNoTracking().Where(assignment => entryIds.Contains(assignment.ShortlistEntryId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShortlistItemTag>> ListTrackedForEntriesAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken) =>
        await context.ShortlistItemTags.Where(assignment => entryIds.Contains(assignment.ShortlistEntryId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShortlistItemTag>> ListTrackedForTagAsync(Guid tagId, CancellationToken cancellationToken) =>
        await context.ShortlistItemTags.Where(assignment => assignment.TagId == tagId).ToListAsync(cancellationToken);
}
