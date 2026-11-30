using Matrimony.Preferences.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Persistence;

public sealed class PreferencesDbContext(DbContextOptions<PreferencesDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "preference";

    protected override string Schema => SchemaName;

    public DbSet<PartnerPreference> PartnerPreferences => Set<PartnerPreference>();
}
