using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Persistence;

public sealed class MatchmakerDbContext(DbContextOptions<MatchmakerDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "crm";

    protected override string Schema => SchemaName;

    public DbSet<MatchmakerStaff> MatchmakerStaff => Set<MatchmakerStaff>();
}
