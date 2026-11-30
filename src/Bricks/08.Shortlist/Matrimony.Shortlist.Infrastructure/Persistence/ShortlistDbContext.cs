using Matrimony.Shortlist.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Shortlist.Infrastructure.Persistence;

public sealed class ShortlistDbContext(DbContextOptions<ShortlistDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "engagement";

    protected override string Schema => SchemaName;

    public DbSet<ShortlistEntry> ShortlistEntries => Set<ShortlistEntry>();
}
