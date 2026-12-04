using Matrimony.DataLayer;
using Matrimony.Interest.Domain.Entities;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Persistence;

public sealed class InterestDbContext(DbContextOptions<InterestDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "engagement";

    public const string InterestNumberSequence = "InterestNumbers";

    protected override string Schema => SchemaName;

    public DbSet<InterestRequest> InterestRequests => Set<InterestRequest>();

    public DbSet<InterestStatusChange> InterestStatusChanges => Set<InterestStatusChange>();

    public DbSet<InterestReply> InterestReplies => Set<InterestReply>();

    public DbSet<InterestMessage> InterestMessages => Set<InterestMessage>();

    public DbSet<InterestReminder> InterestReminders => Set<InterestReminder>();

    public DbSet<InterestConnection> InterestConnections => Set<InterestConnection>();

    public DbSet<InterestPolicy> InterestPolicies => Set<InterestPolicy>();

    public DbSet<InterestAudit> InterestAudits => Set<InterestAudit>();

    public DbSet<InterestOutboxMessage> InterestOutboxMessages => Set<InterestOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasSequence<long>(InterestNumberSequence, SchemaName).StartsAt(1).IncrementsBy(1);
    }
}
