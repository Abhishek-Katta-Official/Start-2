using Matrimony.DataLayer.Conventions;
using Matrimony.Preferences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Preferences.Infrastructure.Persistence.Configurations;

public sealed class PreferenceConfigurationRevisionConfiguration : IEntityTypeConfiguration<PreferenceConfigurationRevision>
{
    public void Configure(EntityTypeBuilder<PreferenceConfigurationRevision> builder)
    {
        builder.ToTable("PreferenceConfigurationRevisions");
        builder.HasIndex(revision => new { revision.Scope, revision.ScopeId, revision.Revision }).IsUnique();
        builder.Property(revision => revision.Scope).StoreAsRequiredString(20);
        builder.Property(revision => revision.Summary).HasMaxLength(500).IsRequired();
    }
}
