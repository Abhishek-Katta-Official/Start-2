using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Crm.Infrastructure.Persistence;

public sealed class CrmDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<CrmDbContext>
{
    protected override string Schema => CrmDbContext.SchemaName;

    protected override CrmDbContext CreateContext(DbContextOptions<CrmDbContext> options) =>
        new(options, new PlatformTenantContext());
}
