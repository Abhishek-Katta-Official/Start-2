using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Persistence;

public sealed class VerificationDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<VerificationDbContext>
{
    protected override string Schema => VerificationDbContext.SchemaName;

    protected override VerificationDbContext CreateContext(DbContextOptions<VerificationDbContext> options) =>
        new(options, new PlatformTenantContext());
}
