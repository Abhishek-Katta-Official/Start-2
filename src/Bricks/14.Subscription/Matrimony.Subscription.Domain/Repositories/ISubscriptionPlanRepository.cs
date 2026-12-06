using Matrimony.Subscription.Domain.Entities;

namespace Matrimony.Subscription.Domain.Repositories;

public interface ISubscriptionPlanRepository
{
    void Add(SubscriptionPlan plan);

    Task<IReadOnlyList<SubscriptionPlan>> ListPublishedAsync(CancellationToken cancellationToken);

    Task<SubscriptionPlan?> FindPublishedByCodeAsync(string code, CancellationToken cancellationToken);

    Task<SubscriptionPlan?> FindAsync(Guid planVersionId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SubscriptionPlan>> ListVersionsAsync(string code, CancellationToken cancellationToken);

    Task<IReadOnlyList<SubscriptionPlan>> ListByIdsAsync(IReadOnlyCollection<Guid> planVersionIds, CancellationToken cancellationToken);
}
