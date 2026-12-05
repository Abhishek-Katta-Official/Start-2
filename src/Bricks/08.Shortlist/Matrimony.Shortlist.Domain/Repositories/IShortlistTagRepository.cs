using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistTagRepository
{
    ShortlistTag Add(ShortlistTag tag);

    void Remove(ShortlistTag tag);

    Task<ShortlistTag?> FindAsync(Guid tagId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistTag>> ListForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);
}
