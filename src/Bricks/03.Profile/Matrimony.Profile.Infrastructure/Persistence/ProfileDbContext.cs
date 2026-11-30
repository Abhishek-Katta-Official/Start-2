using Matrimony.Profile.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Persistence;

public sealed class ProfileDbContext(DbContextOptions<ProfileDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "profile";

    protected override string Schema => SchemaName;

    public DbSet<MemberProfile> MemberProfiles => Set<MemberProfile>();
}
