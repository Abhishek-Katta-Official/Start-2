using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Persistence;

public sealed class BranchDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<BranchDbContext>
{
    protected override string Schema => BranchDbContext.SchemaName;

    protected override BranchDbContext CreateContext(DbContextOptions<BranchDbContext> options) =>
        new(options, new PlatformTenantContext());
}
