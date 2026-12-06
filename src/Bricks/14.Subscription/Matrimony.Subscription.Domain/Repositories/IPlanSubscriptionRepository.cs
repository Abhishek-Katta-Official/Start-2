using Matrimony.Subscription.Domain.Entities;

namespace Matrimony.Subscription.Domain.Repositories;

public interface IPlanSubscriptionRepository
{
    void Add(PlanSubscription subscription);

    void AddHistory(SubscriptionStatusHistory history);

    Task<PlanSubscription?> FindAsync(Guid subscriptionId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanSubscription>> ListForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanSubscription>> ListAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanSubscription>> ListDueToExpireAsync(DateTimeOffset now, int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<SubscriptionStatusHistory>> ListHistoryAsync(Guid subscriptionId, CancellationToken cancellationToken);
}
