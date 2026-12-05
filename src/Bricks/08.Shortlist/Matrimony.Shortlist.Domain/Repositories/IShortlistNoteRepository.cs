using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistNoteRepository
{
    ShortlistNote Add(ShortlistNote note);

    void Remove(ShortlistNote note);

    Task<ShortlistNote?> FindAsync(Guid noteId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistNote>> ListForEntryAsync(Guid entryId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistNote>> ListTrackedForEntriesAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, int>> CountByEntryAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken);
}
