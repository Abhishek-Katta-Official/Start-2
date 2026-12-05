using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.Domain.Repositories;

public interface IShortlistOutboxRepository
{
    ShortlistOutboxMessage Add(ShortlistOutboxMessage message);

    Task<IReadOnlyList<ShortlistOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
