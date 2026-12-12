using Matrimony.PrivacySafety.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public sealed class PrivacyPreferenceConfiguration : IEntityTypeConfiguration<PrivacyPreference>
{
    public void Configure(EntityTypeBuilder<PrivacyPreference> builder)
    {
        builder.ToTable("PrivacyPreferences").MapPrivacyPreferenceColumns().MapPrivacyPreferenceIndexes().MapPrivacyPreferenceConcurrency();
    }
}
