using Matrimony.DataLayer.Conventions;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public static class SafetyRestrictionMappingExtensions
{
    public static EntityTypeBuilder<SafetyRestriction> MapSafetyRestrictionColumns(this EntityTypeBuilder<SafetyRestriction> builder)
    {
        builder.Property(restriction => restriction.RestrictionType).StoreAsRequiredString(30);
        builder.Property(restriction => restriction.Status).StoreAsRequiredString(20);
        builder.Property(restriction => restriction.AppealStatus).StoreAsRequiredString(20);
        builder.Property(restriction => restriction.ReasonCode).HasMaxLength(60).IsRequired();
        builder.Property(restriction => restriction.AppealStatement).HasMaxLength(SafetyRestrictionRules.MaximumAppealLength);
        return builder;
    }

    public static EntityTypeBuilder<SafetyRestriction> MapSafetyRestrictionIndexes(this EntityTypeBuilder<SafetyRestriction> builder)
    {
        builder.Property(restriction => restriction.AppealDecisionReason).HasMaxLength(SafetyRestrictionRules.MaximumAppealLength);
        builder.HasIndex(restriction => new { restriction.SubjectUserId, restriction.Status });
        builder.HasIndex(restriction => new { restriction.Status, restriction.EndsOn });
        return builder;
    }
}
