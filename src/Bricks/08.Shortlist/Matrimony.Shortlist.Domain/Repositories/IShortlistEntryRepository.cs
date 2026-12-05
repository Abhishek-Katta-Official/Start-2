using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistEntryRepository
{
    ShortlistEntry Add(ShortlistEntry entity);

    void Remove(ShortlistEntry entity);

    Task<ShortlistEntry?> FindAsync(Guid entryId, CancellationToken cancellationToken);

    Task<ShortlistEntry?> FindInShortlistAsync(Guid shortlistId, Guid candidateUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistEntry>> ListInShortlistAsync(Guid shortlistId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistEntry>> ListTrackedInShortlistAsync(Guid shortlistId, CancellationToken cancellationToken);

    Task<int> CountInShortlistAsync(Guid shortlistId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, int>> CountByShortlistAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistEntry>> ListAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistEntry>> ListForOwnerAsync(Guid ownerUserId, IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistEntry>> ListTrackedInvolvingAsync(Guid userId, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
