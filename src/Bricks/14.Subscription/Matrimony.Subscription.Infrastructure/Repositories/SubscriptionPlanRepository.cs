using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Repositories;

public sealed class SubscriptionPlanRepository(SubscriptionDbContext context) : ISubscriptionPlanRepository
{
    public void Add(SubscriptionPlan plan) => context.SubscriptionPlans.Add(plan);

    public async Task<IReadOnlyList<SubscriptionPlan>> ListPublishedAsync(CancellationToken cancellationToken) =>
        await context.SubscriptionPlans.AsNoTracking().Where(plan => plan.Status == PlanVersionStatus.Published).OrderBy(plan => plan.SortOrder).ToListAsync(cancellationToken);

    public Task<SubscriptionPlan?> FindPublishedByCodeAsync(string code, CancellationToken cancellationToken) =>
        context.SubscriptionPlans.FirstOrDefaultAsync(plan => plan.Code == code && plan.Status == PlanVersionStatus.Published, cancellationToken);

    public Task<SubscriptionPlan?> FindAsync(Guid planVersionId, CancellationToken cancellationToken) =>
        context.SubscriptionPlans.FirstOrDefaultAsync(plan => plan.Id == planVersionId, cancellationToken);

    public async Task<IReadOnlyList<SubscriptionPlan>> ListVersionsAsync(string code, CancellationToken cancellationToken) =>
        await context.SubscriptionPlans.Where(plan => plan.Code == code).OrderByDescending(plan => plan.Version).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SubscriptionPlan>> ListByIdsAsync(IReadOnlyCollection<Guid> planVersionIds, CancellationToken cancellationToken) =>
        await context.SubscriptionPlans.AsNoTracking().Where(plan => planVersionIds.Contains(plan.Id)).ToListAsync(cancellationToken);
}
