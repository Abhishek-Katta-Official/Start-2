using Matrimony.Subscription.Domain.Entities;

namespace Matrimony.Subscription.Domain.Repositories;

public interface ISubscriptionOutboxRepository
{
    void Add(SubscriptionOutboxMessage message);

    Task<IReadOnlyList<SubscriptionOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken);
}
