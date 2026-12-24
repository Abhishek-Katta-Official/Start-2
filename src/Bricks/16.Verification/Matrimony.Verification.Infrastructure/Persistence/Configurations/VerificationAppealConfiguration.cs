using Matrimony.Verification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Verification.Infrastructure.Persistence.Configurations;

public sealed class VerificationAppealConfiguration : IEntityTypeConfiguration<VerificationAppeal>
{
    public void Configure(EntityTypeBuilder<VerificationAppeal> builder)
    {
        builder.ToTable("VerificationAppeals");
        builder.HasOne<VerificationCase>().WithMany().HasForeignKey(appeal => appeal.VerificationCaseId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(appeal => appeal.Description).HasMaxLength(VerificationAppeal.MaximumLength).IsRequired();
        builder.Property(appeal => appeal.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
    }
}
