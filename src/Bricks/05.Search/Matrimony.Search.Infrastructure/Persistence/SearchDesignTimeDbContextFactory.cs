using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Search.Infrastructure.Persistence;

public sealed class SearchDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<SearchDbContext>
{
    protected override string Schema => SearchDbContext.SchemaName;

    protected override SearchDbContext CreateContext(DbContextOptions<SearchDbContext> options) =>
        new(options, new PlatformTenantContext());
}
