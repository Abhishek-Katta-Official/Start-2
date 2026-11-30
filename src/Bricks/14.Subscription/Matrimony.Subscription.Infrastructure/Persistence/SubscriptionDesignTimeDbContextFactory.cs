using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Subscription.Infrastructure.Persistence;

public sealed class SubscriptionDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<SubscriptionDbContext>
{
    protected override string Schema => SubscriptionDbContext.SchemaName;

    protected override SubscriptionDbContext CreateContext(DbContextOptions<SubscriptionDbContext> options) =>
        new(options, new PlatformTenantContext());
}
