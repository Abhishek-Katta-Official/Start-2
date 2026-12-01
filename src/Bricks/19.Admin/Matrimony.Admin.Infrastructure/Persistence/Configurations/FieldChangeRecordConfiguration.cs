using Matrimony.Admin.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Admin.Infrastructure.Persistence.Configurations;

public sealed class FieldChangeRecordConfiguration : IEntityTypeConfiguration<FieldChangeRecord>
{
    public void Configure(EntityTypeBuilder<FieldChangeRecord> builder)
    {
        builder.ToTable("FieldChanges");
        builder.Property(change => change.Status).StoreAsRequiredString(16);
        ConfigureColumns(builder);
        builder.Ignore(change => change.Area);
        builder.HasIndex(change => new { change.SubjectUserId, change.ChangedOn });
        builder.HasIndex(change => new { change.ChangedBy, change.ChangedOn });
    }

    private static void ConfigureColumns(EntityTypeBuilder<FieldChangeRecord> builder)
    {
        builder.Property(change => change.Source).HasMaxLength(128).IsRequired();
        builder.Property(change => change.EntityName).HasMaxLength(256).IsRequired();
        builder.Property(change => change.Field).HasMaxLength(128).IsRequired();
        builder.Property(change => change.OldValue).HasMaxLength(4000);
        builder.Property(change => change.NewValue).HasMaxLength(4000);
        builder.Property(change => change.ChangedBy).HasMaxLength(64).IsRequired();
    }
}
