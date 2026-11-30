using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Admin.Infrastructure.Persistence;

public sealed class AdminDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<AdminDbContext>
{
    protected override string Schema => AdminDbContext.SchemaName;

    protected override AdminDbContext CreateContext(DbContextOptions<AdminDbContext> options) =>
        new(options, new PlatformTenantContext());
}
