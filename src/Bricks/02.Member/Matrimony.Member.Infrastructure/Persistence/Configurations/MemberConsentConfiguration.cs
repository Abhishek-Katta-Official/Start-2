using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberConsentConfiguration : IEntityTypeConfiguration<MemberConsent>
{
    public void Configure(EntityTypeBuilder<MemberConsent> builder)
    {
        builder.ToTable("MemberConsents");
        builder.Property(consent => consent.ConsentType).StoreAsRequiredString(40);
        builder.Property(consent => consent.ConsentVersion).HasMaxLength(30).IsRequired();
        builder.Property(consent => consent.CaptureChannel).StoreAsRequiredString(20);
        builder.Property(consent => consent.EvidenceReference).HasMaxLength(150);
        builder.HasIndex(consent => new { consent.MemberId, consent.ConsentType, consent.CapturedOn });
    }
}
