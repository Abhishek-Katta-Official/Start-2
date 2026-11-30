using Matrimony.Subscription.Domain.Entities;

namespace Matrimony.Subscription.Domain.Repositories;

public interface IPlanSubscriptionRepository
{
    Task AddAsync(PlanSubscription entity, CancellationToken cancellationToken);

    Task<PlanSubscription?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanSubscription>> ListAsync(CancellationToken cancellationToken);
}
