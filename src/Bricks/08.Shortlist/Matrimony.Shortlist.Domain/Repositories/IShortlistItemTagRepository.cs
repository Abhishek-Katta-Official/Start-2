using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistItemTagRepository
{
    ShortlistItemTag Add(ShortlistItemTag assignment);

    void Remove(ShortlistItemTag assignment);

    Task<ShortlistItemTag?> FindAsync(Guid entryId, Guid tagId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistItemTag>> ListForEntriesAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistItemTag>> ListTrackedForEntriesAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistItemTag>> ListTrackedForTagAsync(Guid tagId, CancellationToken cancellationToken);
}
