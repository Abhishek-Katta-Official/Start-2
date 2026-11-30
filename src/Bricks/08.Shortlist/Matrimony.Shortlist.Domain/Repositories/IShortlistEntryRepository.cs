using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistEntryRepository
{
    Task AddAsync(ShortlistEntry entity, CancellationToken cancellationToken);

    Task<ShortlistEntry?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ShortlistEntry>> ListAsync(CancellationToken cancellationToken);
}
