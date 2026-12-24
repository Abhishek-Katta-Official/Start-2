using Matrimony.Verification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Verification.Infrastructure.Persistence.Configurations;

public sealed class VerificationAuditEntryConfiguration : IEntityTypeConfiguration<VerificationAuditEntry>
{
    public void Configure(EntityTypeBuilder<VerificationAuditEntry> builder)
    {
        builder.ToTable("VerificationAuditEntries");
        builder.Property(entry => entry.Action).HasMaxLength(40).IsRequired();
        builder.Property(entry => entry.Code).HasMaxLength(60);
        builder.HasIndex(entry => new { entry.VerificationCaseId, entry.OccurredOn });
    }
}
