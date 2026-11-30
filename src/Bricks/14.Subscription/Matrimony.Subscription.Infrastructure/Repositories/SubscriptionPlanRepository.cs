using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Repositories;
using Matrimony.Subscription.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Repositories;

public sealed class SubscriptionPlanRepository(SubscriptionDbContext context) : ISubscriptionPlanRepository
{
    public async Task<IReadOnlyList<SubscriptionPlan>> ListAsync(CancellationToken cancellationToken) =>
        await context.SubscriptionPlans.AsNoTracking().OrderBy(plan => plan.SortOrder).ToListAsync(cancellationToken);

    public Task<SubscriptionPlan?> FindByCodeAsync(string code, CancellationToken cancellationToken) =>
        context.SubscriptionPlans.AsNoTracking().FirstOrDefaultAsync(plan => plan.Code == code, cancellationToken);
}
