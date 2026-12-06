using Matrimony.DataLayer.Conventions;
using Matrimony.PrivacySafety.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public sealed class ConsentRecordConfiguration : IEntityTypeConfiguration<ConsentRecord>
{
    public void Configure(EntityTypeBuilder<ConsentRecord> builder)
    {
        builder.ToTable("ConsentRecords");
        builder.Property(record => record.PurposeCode).HasMaxLength(60).IsRequired();
        builder.Property(record => record.Channel).StoreAsRequiredString(20);
        builder.Property(record => record.Status).StoreAsRequiredString(20);
        builder.Property(record => record.EvidenceReference).HasMaxLength(300);
        builder.HasIndex(record => new { record.SubjectUserId, record.PurposeCode, record.CapturedOn });
    }
}
