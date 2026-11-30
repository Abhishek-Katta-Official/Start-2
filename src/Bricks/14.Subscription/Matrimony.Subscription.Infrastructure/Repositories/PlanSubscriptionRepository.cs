using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Repositories;

public sealed class PlanSubscriptionRepository(SubscriptionDbContext context) : IPlanSubscriptionRepository
{
    public void Add(PlanSubscription subscription) => context.PlanSubscriptions.Add(subscription);

    public async Task<IReadOnlyList<PlanSubscription>> ListForOwnerAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        await context.PlanSubscriptions
            .Where(subscription => subscription.OwnerUserId == ownerUserId)
            .OrderByDescending(subscription => subscription.StartsOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PlanSubscription>> ListAsync(CancellationToken cancellationToken) =>
        await context.PlanSubscriptions.AsNoTracking().OrderBy(subscription => subscription.CreatedOn).ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
