using Matrimony.DataLayer.Conventions;
using Matrimony.Preferences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Preferences.Infrastructure.Persistence.Configurations;

public sealed class PreferenceChangeAuditConfiguration : IEntityTypeConfiguration<PreferenceChangeAudit>
{
    public void Configure(EntityTypeBuilder<PreferenceChangeAudit> builder)
    {
        builder.ToTable("PreferenceChangeAudits");
        builder.HasIndex(audit => new { audit.PreferenceSetId, audit.ChangedOn });
        builder.Property(audit => audit.FieldCode).HasMaxLength(100).IsRequired();
        builder.Property(audit => audit.Action).HasMaxLength(30).IsRequired();
        builder.Property(audit => audit.ChangeSource).StoreAsRequiredString(20);
        builder.Property(audit => audit.Reason).HasMaxLength(500);
    }
}
