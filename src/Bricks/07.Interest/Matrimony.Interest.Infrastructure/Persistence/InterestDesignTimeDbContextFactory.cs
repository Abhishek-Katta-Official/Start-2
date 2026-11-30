using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Persistence;

public sealed class InterestDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<InterestDbContext>
{
    protected override string Schema => InterestDbContext.SchemaName;

    protected override InterestDbContext CreateContext(DbContextOptions<InterestDbContext> options) =>
        new(options, new PlatformTenantContext());
}
