using Matrimony.Interest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class InterestAuditConfiguration : IEntityTypeConfiguration<InterestAudit>
{
    public void Configure(EntityTypeBuilder<InterestAudit> builder)
    {
        builder.ToTable("InterestAudits");
        builder.Property(audit => audit.Action).HasMaxLength(60).IsRequired();
        builder.Property(audit => audit.Reason).HasMaxLength(500);
        builder.Property(audit => audit.CorrelationId).HasMaxLength(64);
        builder.Property(audit => audit.Metadata).HasMaxLength(1000);
        ConfigureIndexes(builder);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<InterestAudit> builder)
    {
        builder.HasIndex(audit => new { audit.InterestRequestId, audit.OccurredOn });
        builder.HasIndex(audit => audit.OccurredOn);
    }
}
