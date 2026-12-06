using Matrimony.PrivacySafety.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public sealed class SafetyRestrictionConfiguration : IEntityTypeConfiguration<SafetyRestriction>
{
    public void Configure(EntityTypeBuilder<SafetyRestriction> builder)
    {
        builder.ToTable("SafetyRestrictions").MapSafetyRestrictionColumns().MapSafetyRestrictionIndexes();
    }
}
