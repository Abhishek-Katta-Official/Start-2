using Matrimony.DataLayer;
using Matrimony.Profile.Domain.Entities;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Persistence;

public sealed class ProfileDbContext(DbContextOptions<ProfileDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "profile";

    public const string ProfileNumberSequence = "ProfileNumbers";

    protected override string Schema => SchemaName;

    public DbSet<MemberProfile> MemberProfiles => Set<MemberProfile>();

    public DbSet<ProfileEducation> ProfileEducations => Set<ProfileEducation>();

    public DbSet<ProfileVersion> ProfileVersions => Set<ProfileVersion>();

    public DbSet<ProfileMedia> ProfileMedia => Set<ProfileMedia>();

    public DbSet<ProfileDocument> ProfileDocuments => Set<ProfileDocument>();

    public DbSet<ProfileFieldSetting> ProfileFieldSettings => Set<ProfileFieldSetting>();

    public DbSet<ProfileOutboxMessage> ProfileOutboxMessages => Set<ProfileOutboxMessage>();

    public DbSet<PhotoAccessRequest> PhotoAccessRequests => Set<PhotoAccessRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasSequence<long>(ProfileNumberSequence, SchemaName).StartsAt(1).IncrementsBy(1);
    }
}
