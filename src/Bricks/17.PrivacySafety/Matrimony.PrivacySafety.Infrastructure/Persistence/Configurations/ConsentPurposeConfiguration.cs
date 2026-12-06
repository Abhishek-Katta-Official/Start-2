using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public sealed class ConsentPurposeConfiguration : IEntityTypeConfiguration<ConsentPurpose>
{
    public void Configure(EntityTypeBuilder<ConsentPurpose> builder)
    {
        builder.ToTable("ConsentPurposes").MapConsentPurposeColumns().MapConsentPurposeIndexes();
        builder.HasData(ConsentPurposeSeed.Create());
    }
}
