using Matrimony.Admin.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Admin.Infrastructure.Persistence;

public sealed class AdminDbContext(DbContextOptions<AdminDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "admin";

    protected override string Schema => SchemaName;

    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    public DbSet<FieldChangeRecord> FieldChanges => Set<FieldChangeRecord>();

    public DbSet<ConfigurationDocument> ConfigurationDocuments => Set<ConfigurationDocument>();

    public DbSet<BackOfficeCase> BackOfficeCases => Set<BackOfficeCase>();
}
