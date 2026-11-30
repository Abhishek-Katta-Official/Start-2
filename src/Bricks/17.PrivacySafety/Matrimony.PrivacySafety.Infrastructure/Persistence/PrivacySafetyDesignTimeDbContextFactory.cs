using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence;

public sealed class PrivacySafetyDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<PrivacySafetyDbContext>
{
    protected override string Schema => PrivacySafetyDbContext.SchemaName;

    protected override PrivacySafetyDbContext CreateContext(DbContextOptions<PrivacySafetyDbContext> options) =>
        new(options, new PlatformTenantContext());
}
