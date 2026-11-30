using Matrimony.Notification.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Notification.Infrastructure.Persistence;

public sealed class NotificationDbContext(DbContextOptions<NotificationDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "notification";

    protected override string Schema => SchemaName;

    public DbSet<NotificationMessage> NotificationMessages => Set<NotificationMessage>();
}
