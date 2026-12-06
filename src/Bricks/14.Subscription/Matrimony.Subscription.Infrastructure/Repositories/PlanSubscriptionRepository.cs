using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Repositories;

public sealed class PlanSubscriptionRepository(SubscriptionDbContext context) : IPlanSubscriptionRepository
{
    public void Add(PlanSubscription subscription) => context.PlanSubscriptions.Add(subscription);

    public void AddHistory(SubscriptionStatusHistory history) => context.SubscriptionStatusHistory.Add(history);

    public Task<PlanSubscription?> FindAsync(Guid subscriptionId, CancellationToken cancellationToken) =>
        context.PlanSubscriptions.FirstOrDefaultAsync(subscription => subscription.Id == subscriptionId, cancellationToken);

    public async Task<IReadOnlyList<PlanSubscription>> ListForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        await context.PlanSubscriptions
            .Where(subscription => subscription.OwnerUserId == ownerUserId)
            .OrderByDescending(subscription => subscription.StartsOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PlanSubscription>> ListAsync(int take, CancellationToken cancellationToken) =>
        await context.PlanSubscriptions.AsNoTracking().OrderByDescending(subscription => subscription.CreatedOn).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PlanSubscription>> ListDueToExpireAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await context.PlanSubscriptions
            .Where(subscription => subscription.Status == PlanSubscriptionStatus.Active && subscription.EndsOn != null && subscription.EndsOn <= now)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SubscriptionStatusHistory>> ListHistoryAsync(Guid subscriptionId, CancellationToken cancellationToken) =>
        await context.SubscriptionStatusHistory.AsNoTracking().Where(history => history.SubscriptionId == subscriptionId).OrderBy(history => history.ChangedOn).ToListAsync(cancellationToken);
}
