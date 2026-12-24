using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Persistence;

public sealed class MatchmakerDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<MatchmakerDbContext>
{
    protected override string Schema => MatchmakerDbContext.MigrationHistorySchemaName;

    protected override MatchmakerDbContext CreateContext(DbContextOptions<MatchmakerDbContext> options) =>
        new(options, new PlatformTenantContext());
}
