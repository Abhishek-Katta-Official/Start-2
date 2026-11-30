using Matrimony.Reporting.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Reporting.Infrastructure.Persistence;

public sealed class ReportingDbContext(DbContextOptions<ReportingDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "analytics";

    protected override string Schema => SchemaName;

    public DbSet<ReportDefinition> ReportDefinitions => Set<ReportDefinition>();
}
