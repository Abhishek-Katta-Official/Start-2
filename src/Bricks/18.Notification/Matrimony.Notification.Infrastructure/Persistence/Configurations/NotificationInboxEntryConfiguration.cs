using Matrimony.DataLayer.Conventions;
using Matrimony.Notification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Notification.Infrastructure.Persistence.Configurations;

public sealed class NotificationInboxEntryConfiguration : IEntityTypeConfiguration<NotificationInboxEntry>
{
    public void Configure(EntityTypeBuilder<NotificationInboxEntry> builder)
    {
        builder.ToTable("NotificationInboxEntries");
        MapColumns(builder);
        builder.HasIndex(entry => new { entry.SourceModule, entry.SourceEventId, entry.RecipientUserId, entry.TypeCode }).IsUnique();
        builder.HasIndex(entry => entry.ReceivedOn);
    }

    private static void MapColumns(EntityTypeBuilder<NotificationInboxEntry> builder)
    {
        builder.Property(entry => entry.SourceModule).HasMaxLength(40).IsRequired();
        builder.Property(entry => entry.TypeCode).HasMaxLength(80).IsRequired();
        builder.Property(entry => entry.ProcessingStatus).StoreAsRequiredString(20);
        builder.Property(entry => entry.Outcome).HasMaxLength(60);
    }
}
