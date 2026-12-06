using Matrimony.PrivacySafety.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public sealed class PrivacyAuditEntryConfiguration : IEntityTypeConfiguration<PrivacyAuditEntry>
{
    public void Configure(EntityTypeBuilder<PrivacyAuditEntry> builder)
    {
        builder.ToTable("PrivacyAuditEntries");
        builder.Property(entry => entry.Action).HasMaxLength(60).IsRequired();
        builder.Property(entry => entry.ResourceType).HasMaxLength(60).IsRequired();
        builder.Property(entry => entry.Result).HasMaxLength(120).IsRequired();
        builder.HasIndex(entry => new { entry.SubjectUserId, entry.OccurredOn });
        builder.HasIndex(entry => entry.OccurredOn);
    }
}
