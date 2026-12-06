using Matrimony.Tenant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Tenant.Infrastructure.Persistence.Configurations;

public sealed class TenantAuditEntryConfiguration : IEntityTypeConfiguration<TenantAuditEntry>
{
    public void Configure(EntityTypeBuilder<TenantAuditEntry> builder)
    {
        builder.ToTable("TenantAuditEntries");
        builder.Property(entry => entry.Action).HasMaxLength(60).IsRequired();
        builder.Property(entry => entry.Reason).HasMaxLength(500);
        builder.Property(entry => entry.ChangeSummary).HasMaxLength(1000);
        builder.HasIndex(entry => new { entry.TenantId, entry.OccurredOn });
    }
}
