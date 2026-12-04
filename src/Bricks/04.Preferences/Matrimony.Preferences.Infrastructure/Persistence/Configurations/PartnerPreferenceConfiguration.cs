using Matrimony.DataLayer.Conventions;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Preferences.Infrastructure.Persistence.Configurations;

public sealed class PartnerPreferenceConfiguration : IEntityTypeConfiguration<PartnerPreference>
{
    public void Configure(EntityTypeBuilder<PartnerPreference> builder)
    {
        builder.ToTable("PartnerPreferences");
        ConfigureIndexes(builder);
        ConfigureColumns(builder);
        ConfigureCriteria(builder);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<PartnerPreference> builder)
    {
        builder.HasIndex(preference => preference.OwnerUserId).IsUnique();
        builder.HasIndex(preference => preference.PreferenceNumber).IsUnique().HasFilter("[PreferenceNumber] IS NOT NULL");
        builder.HasIndex(preference => new { preference.Status, preference.EffectiveTo });
    }

    private static void ConfigureColumns(EntityTypeBuilder<PartnerPreference> builder)
    {
        builder.Property(preference => preference.PreferenceNumber).HasMaxLength(30);
        builder.Property(preference => preference.Name).HasMaxLength(100).IsRequired();
        builder.Property(preference => preference.Description).HasMaxLength(500);
        builder.Property(preference => preference.Status).StoreAsRequiredString(20);
        builder.Property(preference => preference.Visibility).StoreAsRequiredString(20);
    }

    private static void ConfigureCriteria(EntityTypeBuilder<PartnerPreference> builder)
    {
        builder.Property(preference => preference.Criteria).HasColumnName("DraftCriteria").StoreAsCriteriaJson();
        builder.Property(preference => preference.PublishedCriteria).StoreAsCriteriaJson();
        builder.Property(preference => preference.LegacyCriteria).HasColumnType("nvarchar(max)");
        builder.Ignore(preference => preference.NeedsNewVersion);
    }
}
