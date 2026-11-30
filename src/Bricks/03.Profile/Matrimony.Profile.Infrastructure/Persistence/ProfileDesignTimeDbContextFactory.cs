using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Persistence;

public sealed class ProfileDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<ProfileDbContext>
{
    protected override string Schema => ProfileDbContext.SchemaName;

    protected override ProfileDbContext CreateContext(DbContextOptions<ProfileDbContext> options) =>
        new(options, new PlatformTenantContext());
}
