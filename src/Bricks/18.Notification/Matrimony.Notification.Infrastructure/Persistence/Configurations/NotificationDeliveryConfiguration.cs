using Matrimony.DataLayer.Conventions;
using Matrimony.Notification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Notification.Infrastructure.Persistence.Configurations;

public sealed class NotificationDeliveryConfiguration : IEntityTypeConfiguration<NotificationDelivery>
{
    public void Configure(EntityTypeBuilder<NotificationDelivery> builder)
    {
        builder.ToTable("NotificationDeliveries");
        MapColumns(builder);
        MapContent(builder);
        builder.HasIndex(delivery => new { delivery.NotificationId, delivery.Channel, delivery.Occurrence }).IsUnique();
        builder.HasIndex(delivery => new { delivery.Status, delivery.NextAttemptOn });
    }

    private static void MapColumns(EntityTypeBuilder<NotificationDelivery> builder)
    {
        builder.Property(delivery => delivery.Channel).StoreAsRequiredString(20);
        builder.Property(delivery => delivery.Status).StoreAsRequiredString(20);
        builder.Property(delivery => delivery.FailureKind).StoreAsRequiredString(20);
        builder.Property(delivery => delivery.FailureCode).HasMaxLength(60);
    }

    private static void MapContent(EntityTypeBuilder<NotificationDelivery> builder)
    {
        builder.Property(delivery => delivery.Provider).HasMaxLength(60);
        builder.Property(delivery => delivery.ProviderMessageReference).HasMaxLength(200);
        builder.Property(delivery => delivery.RenderedSubject).HasMaxLength(NotificationDelivery.MaximumSubjectLength);
        builder.Property(delivery => delivery.RenderedBody).HasMaxLength(NotificationDelivery.MaximumBodyLength);
    }
}
