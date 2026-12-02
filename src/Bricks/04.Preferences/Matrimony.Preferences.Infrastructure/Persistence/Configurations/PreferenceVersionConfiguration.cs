using Matrimony.DataLayer.Conventions;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Preferences.Infrastructure.Persistence.Configurations;

public sealed class PreferenceVersionConfiguration : IEntityTypeConfiguration<PreferenceVersion>
{
    public void Configure(EntityTypeBuilder<PreferenceVersion> builder)
    {
        builder.ToTable("PreferenceVersions");
        builder.HasIndex(version => new { version.PreferenceSetId, version.VersionNumber }).IsUnique();
        builder.Property(version => version.Criteria).StoreAsCriteriaJson();
        builder.Property(version => version.ChangeType).StoreAsRequiredString(20);
        builder.Property(version => version.Status).StoreAsRequiredString(20);
        builder.Property(version => version.ChangeSummary).HasMaxLength(500);
    }
}
