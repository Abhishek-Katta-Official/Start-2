using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistActivityRepository
{
    ShortlistActivity Add(ShortlistActivity activity);

    Task<IReadOnlyList<ShortlistActivity>> ListForEntryAsync(Guid entryId, CancellationToken cancellationToken);
}
