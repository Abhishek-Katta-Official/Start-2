using Matrimony.DataLayer.Conventions;
using Matrimony.PrivacySafety.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public static class PrivacyPreferenceMappingExtensions
{
    public static EntityTypeBuilder<PrivacyPreference> MapPrivacyPreferenceColumns(this EntityTypeBuilder<PrivacyPreference> builder)
    {
        builder.Property(preference => preference.ProfileDiscoverability).StoreAsRequiredString(30);
        builder.Property(preference => preference.PhotoVisibility).StoreAsRequiredString(20);
        builder.Property(preference => preference.ContactVisibility).StoreAsRequiredString(20);
        builder.Property(preference => preference.OnlineStatusVisibility).StoreAsRequiredString(20);
        builder.Property(preference => preference.LastSeenVisibility).StoreAsRequiredString(20);
        return builder;
    }

    public static EntityTypeBuilder<PrivacyPreference> MapPrivacyPreferenceConcurrency(this EntityTypeBuilder<PrivacyPreference> builder)
    {
        builder.Property(preference => preference.Version).IsConcurrencyToken();
        return builder;
    }

    public static EntityTypeBuilder<PrivacyPreference> MapPrivacyPreferenceIndexes(this EntityTypeBuilder<PrivacyPreference> builder)
    {
        builder.HasIndex(preference => preference.SubjectUserId).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(preference => preference.ProfileDiscoverability);
        return builder;
    }
}
