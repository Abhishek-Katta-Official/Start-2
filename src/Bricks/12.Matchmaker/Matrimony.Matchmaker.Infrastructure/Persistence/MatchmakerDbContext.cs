using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Persistence;

public sealed class MatchmakerDbContext(DbContextOptions<MatchmakerDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "matchmaker";
    public const string MigrationHistorySchemaName = "crm";

    protected override string Schema => SchemaName;

    public DbSet<MatchmakerStaff> MatchmakerStaff => Set<MatchmakerStaff>();

    public DbSet<MatchmakerAssignment> MatchmakerAssignments => Set<MatchmakerAssignment>();

    public DbSet<MatchmakerDelegation> MatchmakerDelegations => Set<MatchmakerDelegation>();

    public DbSet<MatchmakerProposal> MatchmakerProposals => Set<MatchmakerProposal>();

    public DbSet<MatchmakerActivity> MatchmakerActivities => Set<MatchmakerActivity>();

    public DbSet<MatchmakerOutboxMessage> MatchmakerOutboxMessages => Set<MatchmakerOutboxMessage>();
}
