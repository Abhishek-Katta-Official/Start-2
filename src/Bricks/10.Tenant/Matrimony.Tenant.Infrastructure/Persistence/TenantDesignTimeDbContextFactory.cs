using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Tenant.Infrastructure.Persistence;

public sealed class TenantDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<TenantDbContext>
{
    protected override string Schema => TenantDbContext.SchemaName;

    protected override TenantDbContext CreateContext(DbContextOptions<TenantDbContext> options) =>
        new(options, new PlatformTenantContext());
}
