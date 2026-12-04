using Matrimony.Interest.Domain.Entities;

namespace Matrimony.Interest.Domain.Repositories;

public interface IInterestOutboxRepository
{
    InterestOutboxMessage Add(InterestOutboxMessage message);

    Task<IReadOnlyList<InterestOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
