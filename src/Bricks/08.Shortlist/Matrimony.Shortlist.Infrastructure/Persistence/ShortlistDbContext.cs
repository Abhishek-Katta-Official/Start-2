using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Persistence;

public sealed class ShortlistDbContext(DbContextOptions<ShortlistDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "engagement";

    protected override string Schema => SchemaName;

    public DbSet<MemberShortlist> MemberShortlists => Set<MemberShortlist>();

    public DbSet<ShortlistEntry> ShortlistEntries => Set<ShortlistEntry>();

    public DbSet<ShortlistSettings> ShortlistSettings => Set<ShortlistSettings>();
}
