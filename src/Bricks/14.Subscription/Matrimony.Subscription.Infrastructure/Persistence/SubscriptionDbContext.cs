using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Matrimony.Subscription.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Persistence;

public sealed class SubscriptionDbContext(DbContextOptions<SubscriptionDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "commerce";

    public const string SubscriptionNumberSequence = "SubscriptionNumbers";

    protected override string Schema => SchemaName;

    public DbSet<PlanSubscription> PlanSubscriptions => Set<PlanSubscription>();

    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();

    public DbSet<PlanEntitlement> PlanEntitlements => Set<PlanEntitlement>();

    public DbSet<SubscriptionStatusHistory> SubscriptionStatusHistory => Set<SubscriptionStatusHistory>();

    public DbSet<SubscriptionOutboxMessage> SubscriptionOutboxMessages => Set<SubscriptionOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasSequence<long>(SubscriptionNumberSequence, SchemaName).StartsAt(1).IncrementsBy(1);
    }
}
