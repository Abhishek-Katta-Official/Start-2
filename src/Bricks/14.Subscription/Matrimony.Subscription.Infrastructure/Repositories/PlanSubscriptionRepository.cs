using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Repositories;

public sealed class PlanSubscriptionRepository(SubscriptionDbContext context) : IPlanSubscriptionRepository
{
    public async Task AddAsync(PlanSubscription entity, CancellationToken cancellationToken)
    {
        context.PlanSubscriptions.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    public Task<PlanSubscription?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.PlanSubscriptions.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<PlanSubscription>> ListAsync(CancellationToken cancellationToken) =>
        await context.PlanSubscriptions
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);
}
