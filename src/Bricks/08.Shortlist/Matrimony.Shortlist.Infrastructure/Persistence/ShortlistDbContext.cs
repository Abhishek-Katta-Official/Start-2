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

    public DbSet<ShortlistNote> ShortlistNotes => Set<ShortlistNote>();

    public DbSet<ShortlistTag> ShortlistTags => Set<ShortlistTag>();

    public DbSet<ShortlistItemTag> ShortlistItemTags => Set<ShortlistItemTag>();

    public DbSet<ShortlistReminder> ShortlistReminders => Set<ShortlistReminder>();

    public DbSet<ShortlistActivity> ShortlistActivities => Set<ShortlistActivity>();

    public DbSet<ShortlistOutboxMessage> ShortlistOutboxMessages => Set<ShortlistOutboxMessage>();
}
