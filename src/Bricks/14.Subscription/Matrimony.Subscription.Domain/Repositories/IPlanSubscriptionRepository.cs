using Matrimony.Subscription.Domain.Entities;

namespace Matrimony.Subscription.Domain.Repositories;

public interface IPlanSubscriptionRepository
{
    void Add(PlanSubscription subscription);

    Task<IReadOnlyList<PlanSubscription>> ListForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanSubscription>> ListAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
