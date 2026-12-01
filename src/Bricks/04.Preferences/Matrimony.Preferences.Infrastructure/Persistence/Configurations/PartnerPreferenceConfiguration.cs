using Matrimony.Preferences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Preferences.Infrastructure.Persistence.Configurations;

public sealed class PartnerPreferenceConfiguration : IEntityTypeConfiguration<PartnerPreference>
{
    public void Configure(EntityTypeBuilder<PartnerPreference> builder)
    {
        builder.ToTable("PartnerPreferences");
        builder.HasIndex(preference => preference.OwnerUserId).IsUnique();
        builder.ComplexProperty(preference => preference.Criteria, criteria => criteria.ToJson());
    }
}
