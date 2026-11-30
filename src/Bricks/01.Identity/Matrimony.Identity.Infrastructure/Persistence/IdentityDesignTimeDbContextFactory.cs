using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Persistence;

public sealed class IdentityDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<IdentityDbContext>
{
    protected override string Schema => IdentityDbContext.SchemaName;

    protected override IdentityDbContext CreateContext(DbContextOptions<IdentityDbContext> options) =>
        new(options, new PlatformTenantContext());
}
