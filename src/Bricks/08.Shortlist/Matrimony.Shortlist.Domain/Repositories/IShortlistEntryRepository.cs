using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistEntryRepository
{
    ShortlistEntry Add(ShortlistEntry entity);

    void Remove(ShortlistEntry entity);

    Task<ShortlistEntry?> FindAsync(Guid ownerUserId, Guid candidateUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistEntry>> ListForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<int> CountForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistEntry>> ListAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
