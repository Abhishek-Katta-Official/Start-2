using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Reporting.Infrastructure.Persistence;

public sealed class ReportingDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<ReportingDbContext>
{
    protected override string Schema => ReportingDbContext.SchemaName;

    protected override ReportingDbContext CreateContext(DbContextOptions<ReportingDbContext> options) =>
        new(options, new PlatformTenantContext());
}
