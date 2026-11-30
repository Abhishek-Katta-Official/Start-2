using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Persistence;

public sealed class ShortlistDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<ShortlistDbContext>
{
    protected override string Schema => ShortlistDbContext.SchemaName;

    protected override ShortlistDbContext CreateContext(DbContextOptions<ShortlistDbContext> options) =>
        new(options, new PlatformTenantContext());
}
