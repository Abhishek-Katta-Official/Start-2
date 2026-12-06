using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Tenant.Infrastructure.Persistence;

public sealed class TenantDbContext(DbContextOptions<TenantDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "tenant";

    protected override string Schema => SchemaName;

    public DbSet<BureauTenant> BureauTenants => Set<BureauTenant>();

    public DbSet<TenantStatusHistory> TenantStatusHistory => Set<TenantStatusHistory>();

    public DbSet<TenantAuditEntry> TenantAuditEntries => Set<TenantAuditEntry>();

    public DbSet<TenantProvisioningJob> TenantProvisioningJobs => Set<TenantProvisioningJob>();

    public DbSet<TenantInvitation> TenantInvitations => Set<TenantInvitation>();

    public DbSet<TenantUser> TenantUsers => Set<TenantUser>();

    public DbSet<TenantOutboxMessage> TenantOutboxMessages => Set<TenantOutboxMessage>();
}
