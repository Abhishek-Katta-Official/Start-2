using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public sealed class ConsentTextConfiguration : IEntityTypeConfiguration<ConsentText>
{
    public void Configure(EntityTypeBuilder<ConsentText> builder)
    {
        builder.ToTable("ConsentTexts");
        builder.Property(text => text.PurposeCode).HasMaxLength(60).IsRequired();
        builder.Property(text => text.Wording).HasMaxLength(ConsentRules.MaximumWordingLength).IsRequired();
        builder.HasIndex(text => new { text.PurposeCode, text.Version }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasData(ConsentTextSeed.Create());
    }
}
