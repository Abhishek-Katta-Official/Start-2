using Matrimony.DataLayer;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Persistence;

public sealed class PreferencesDbContext(DbContextOptions<PreferencesDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "preference";

    public const string PreferenceNumberSequence = "PreferenceNumbers";

    protected override string Schema => SchemaName;

    public DbSet<PartnerPreference> PartnerPreferences => Set<PartnerPreference>();

    public DbSet<PreferenceVersion> PreferenceVersions => Set<PreferenceVersion>();

    public DbSet<PreferenceChangeAudit> PreferenceChangeAudits => Set<PreferenceChangeAudit>();

    public DbSet<PreferenceFieldSetting> PreferenceFieldSettings => Set<PreferenceFieldSetting>();

    public DbSet<PreferenceConfigurationRevision> PreferenceConfigurationRevisions => Set<PreferenceConfigurationRevision>();

    public DbSet<PreferenceTemplate> PreferenceTemplates => Set<PreferenceTemplate>();

    public DbSet<PreferenceOutboxMessage> PreferenceOutboxMessages => Set<PreferenceOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasSequence<long>(PreferenceNumberSequence, SchemaName).StartsAt(1).IncrementsBy(1);
    }
}
