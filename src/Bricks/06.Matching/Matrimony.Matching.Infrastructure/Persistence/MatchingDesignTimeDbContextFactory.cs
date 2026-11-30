using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matching.Infrastructure.Persistence;

public sealed class MatchingDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<MatchingDbContext>
{
    protected override string Schema => MatchingDbContext.SchemaName;

    protected override MatchingDbContext CreateContext(DbContextOptions<MatchingDbContext> options) =>
        new(options, new PlatformTenantContext());
}
