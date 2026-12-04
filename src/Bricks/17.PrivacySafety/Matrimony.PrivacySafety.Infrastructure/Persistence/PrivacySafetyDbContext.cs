using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence;

public sealed class PrivacySafetyDbContext(DbContextOptions<PrivacySafetyDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "privacy";

    protected override string Schema => SchemaName;

    public DbSet<AbuseReport> AbuseReports => Set<AbuseReport>();

    public DbSet<MemberBlock> MemberBlocks => Set<MemberBlock>();
}
