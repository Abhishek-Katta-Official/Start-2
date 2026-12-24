using Matrimony.Verification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Verification.Infrastructure.Persistence.Configurations;

public sealed class VerificationEvidenceConfiguration : IEntityTypeConfiguration<VerificationEvidence>
{
    public void Configure(EntityTypeBuilder<VerificationEvidence> builder)
    {
        builder.ToTable("VerificationEvidence");
        builder.HasOne<VerificationCase>().WithMany().HasForeignKey(file => file.VerificationCaseId).OnDelete(DeleteBehavior.Restrict);
        ConfigureColumns(builder);
    }

    private static void ConfigureColumns(EntityTypeBuilder<VerificationEvidence> builder)
    {
        builder.Property(file => file.StorageKey).HasMaxLength(400);
        builder.Property(file => file.FileName).HasMaxLength(150).IsRequired();
        builder.Property(file => file.ContentType).HasMaxLength(60).IsRequired();
        builder.Property(file => file.Checksum).HasMaxLength(64).IsRequired();
        builder.Property(file => file.ScannerName).HasMaxLength(60).IsRequired();
    }
}
