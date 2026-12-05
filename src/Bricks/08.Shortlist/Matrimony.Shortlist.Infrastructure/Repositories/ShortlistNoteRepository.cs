using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Repositories;

public sealed class ShortlistNoteRepository(ShortlistDbContext context) : IShortlistNoteRepository
{
    public ShortlistNote Add(ShortlistNote note) => context.ShortlistNotes.Add(note).Entity;

    public void Remove(ShortlistNote note) => context.ShortlistNotes.Remove(note);

    public Task<ShortlistNote?> FindAsync(Guid noteId, CancellationToken cancellationToken) =>
        context.ShortlistNotes.FirstOrDefaultAsync(note => note.Id == noteId, cancellationToken);

    public async Task<IReadOnlyList<ShortlistNote>> ListForEntryAsync(Guid entryId, CancellationToken cancellationToken) =>
        await context.ShortlistNotes.AsNoTracking().Where(note => note.ShortlistEntryId == entryId).OrderByDescending(note => note.WrittenOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ShortlistNote>> ListTrackedForEntriesAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken) =>
        await context.ShortlistNotes.Where(note => entryIds.Contains(note.ShortlistEntryId)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, int>> CountByEntryAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken) =>
        await context.ShortlistNotes
            .Where(note => entryIds.Contains(note.ShortlistEntryId))
            .GroupBy(note => note.ShortlistEntryId)
            .ToDictionaryAsync(group => group.Key, group => group.Count(), cancellationToken);
}
