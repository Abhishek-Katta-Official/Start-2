using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Persistence;

public sealed class NotificationDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<NotificationDbContext>
{
    protected override string Schema => NotificationDbContext.SchemaName;

    protected override NotificationDbContext CreateContext(DbContextOptions<NotificationDbContext> options) =>
        new(options, new PlatformTenantContext());
}
