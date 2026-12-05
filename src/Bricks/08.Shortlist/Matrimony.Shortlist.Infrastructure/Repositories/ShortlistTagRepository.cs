using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistTagRepository(ShortlistDbContext context) : IShortlistTagRepository
{
    public ShortlistTag Add(ShortlistTag tag) => context.ShortlistTags.Add(tag).Entity;

    public void Remove(ShortlistTag tag) => context.ShortlistTags.Remove(tag);

    public Task<ShortlistTag?> FindAsync(Guid tagId, CancellationToken cancellationToken) =>
        context.ShortlistTags.FirstOrDefaultAsync(tag => tag.Id == tagId, cancellationToken);

    public async Task<IReadOnlyList<ShortlistTag>> ListForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        await context.ShortlistTags
            .Where(tag => tag.OwnerUserId == ownerUserId)
            .OrderByDescending(tag => tag.IsSystemDefined)
            .ThenBy(tag => tag.Name)
            .ToListAsync(cancellationToken);
}
