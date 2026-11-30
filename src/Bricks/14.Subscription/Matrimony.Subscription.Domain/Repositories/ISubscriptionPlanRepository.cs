using Matrimony.Subscription.Domain.Entities;

namespace Matrimony.Subscription.Domain.Repositories;

public interface ISubscriptionPlanRepository
{
    Task<IReadOnlyList<SubscriptionPlan>> ListAsync(CancellationToken cancellationToken);

    Task<SubscriptionPlan?> FindByCodeAsync(string code, CancellationToken cancellationToken);
}
