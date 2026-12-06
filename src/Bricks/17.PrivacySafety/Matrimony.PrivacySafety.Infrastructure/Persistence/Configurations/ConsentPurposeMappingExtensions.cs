using Matrimony.DataLayer.Conventions;
using Matrimony.PrivacySafety.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public static class ConsentPurposeMappingExtensions
{
    public static EntityTypeBuilder<ConsentPurpose> MapConsentPurposeColumns(this EntityTypeBuilder<ConsentPurpose> builder)
    {
        builder.Property(purpose => purpose.Code).HasMaxLength(60).IsRequired();
        builder.Property(purpose => purpose.Name).HasMaxLength(120).IsRequired();
        builder.Property(purpose => purpose.Description).HasMaxLength(500).IsRequired();
        builder.Property(purpose => purpose.Category).StoreAsRequiredString(30);
        builder.Property(purpose => purpose.AllowedChannels).HasMaxLength(100).IsRequired();
        return builder;
    }

    public static EntityTypeBuilder<ConsentPurpose> MapConsentPurposeIndexes(this EntityTypeBuilder<ConsentPurpose> builder)
    {
        builder.HasIndex(purpose => purpose.Code).IsUnique().HasFilter("[IsDeleted] = 0");
        return builder;
    }
}
