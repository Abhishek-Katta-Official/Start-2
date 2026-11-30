using Matrimony.Subscription.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Persistence;

public sealed class SubscriptionDbContext(DbContextOptions<SubscriptionDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "commerce";

    protected override string Schema => SchemaName;

    public DbSet<PlanSubscription> PlanSubscriptions => Set<PlanSubscription>();

    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
}
