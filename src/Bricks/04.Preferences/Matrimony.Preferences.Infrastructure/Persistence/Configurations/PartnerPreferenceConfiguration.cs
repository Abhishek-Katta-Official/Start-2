using Matrimony.Preferences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Preferences.Infrastructure.Persistence.Configurations;

public sealed class PartnerPreferenceConfiguration : IEntityTypeConfiguration<PartnerPreference>
{
    public void Configure(EntityTypeBuilder<PartnerPreference> builder)
    {
        builder.ToTable("PartnerPreferences");

        builder.Property(entity => entity.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(entity => entity.Status);
    }
}
