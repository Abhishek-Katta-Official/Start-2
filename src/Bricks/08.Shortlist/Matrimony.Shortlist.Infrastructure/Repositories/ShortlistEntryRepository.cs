using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistEntryRepository(ShortlistDbContext context) : IShortlistEntryRepository
{
    public ShortlistEntry Add(ShortlistEntry entity) => context.ShortlistEntries.Add(entity).Entity;

    public void Remove(ShortlistEntry entity) => context.ShortlistEntries.Remove(entity);

    public Task<ShortlistEntry?> FindAsync(Guid entryId, CancellationToken cancellationToken) =>
        context.ShortlistEntries.FirstOrDefaultAsync(entry => entry.Id == entryId, cancellationToken);

    public Task<ShortlistEntry?> FindInShortlistAsync(Guid shortlistId, Guid candidateUserId, CancellationToken cancellationToken) =>
        context.ShortlistEntries.FirstOrDefaultAsync(entry => entry.ShortlistId == shortlistId && entry.CandidateUserId == candidateUserId, cancellationToken);

    public async Task<IReadOnlyList<ShortlistEntry>> ListInShortlistAsync(Guid shortlistId, CancellationToken cancellationToken) =>
        await context.ShortlistEntries.AsNoTracking()
            .Where(entry => entry.ShortlistId == shortlistId)
            .OrderBy(entry => entry.DisplayOrder)
            .ThenByDescending(entry => entry.CreatedOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShortlistEntry>> ListTrackedInShortlistAsync(Guid shortlistId, CancellationToken cancellationToken) =>
        await context.ShortlistEntries.Where(entry => entry.ShortlistId == shortlistId).ToListAsync(cancellationToken);

    public Task<int> CountInShortlistAsync(Guid shortlistId, CancellationToken cancellationToken) =>
        context.ShortlistEntries.CountAsync(entry => entry.ShortlistId == shortlistId, cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, int>> CountByShortlistAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        await context.ShortlistEntries
            .Where(entry => entry.OwnerUserId == ownerUserId)
            .GroupBy(entry => entry.ShortlistId)
            .ToDictionaryAsync(group => group.Key, group => group.Count(), cancellationToken);

    public async Task<IReadOnlyList<ShortlistEntry>> ListAsync(CancellationToken cancellationToken) =>
        await context.ShortlistEntries.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShortlistEntry>> ListForOwnerAsync(Guid ownerUserId, IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken) =>
        await context.ShortlistEntries.AsNoTracking().Where(entry => entry.OwnerUserId == ownerUserId && entryIds.Contains(entry.Id)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShortlistEntry>> ListTrackedInvolvingAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.ShortlistEntries.Where(entry => entry.OwnerUserId == userId || entry.CandidateUserId == userId).ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
