using Matrimony.DataLayer.Conventions;
using Matrimony.Notification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Notification.Infrastructure.Persistence.Configurations;

public sealed class UserNotificationConfiguration : IEntityTypeConfiguration<UserNotification>
{
    public const string OpenGroupIndex = "IX_UserNotifications_OpenGroup";

    public void Configure(EntityTypeBuilder<UserNotification> builder)
    {
        builder.ToTable("UserNotifications");
        MapText(builder);
        MapContent(builder);
        MapStates(builder);
        MapDeliveries(builder);
        MapIndexes(builder);
    }

    private static void MapText(EntityTypeBuilder<UserNotification> builder)
    {
        builder.Property(notification => notification.NotificationNumber).HasMaxLength(20).IsRequired();
        builder.Property(notification => notification.TypeCode).HasMaxLength(80).IsRequired();
        builder.Property(notification => notification.TemplateCode).HasMaxLength(80).IsRequired();
        builder.Property(notification => notification.SourceModule).HasMaxLength(40).IsRequired();
        builder.Property(notification => notification.GroupKey).HasMaxLength(UserNotification.MaximumGroupKeyLength);
    }

    private static void MapContent(EntityTypeBuilder<UserNotification> builder)
    {
        builder.Property(notification => notification.PayloadJson).HasMaxLength(UserNotification.MaximumPayloadLength).IsRequired();
        builder.Property(notification => notification.DeepLink).HasMaxLength(200);
        builder.Property(notification => notification.Title).HasMaxLength(UserNotification.MaximumTitleLength).IsRequired();
        builder.Property(notification => notification.Body).HasMaxLength(UserNotification.MaximumBodyLength).IsRequired();
    }

    private static void MapStates(EntityTypeBuilder<UserNotification> builder)
    {
        builder.Property(notification => notification.Category).StoreAsRequiredString(20);
        builder.Property(notification => notification.Priority).StoreAsRequiredString(20);
        builder.Property(notification => notification.Status).StoreAsRequiredString(20);
    }

    private static void MapDeliveries(EntityTypeBuilder<UserNotification> builder)
    {
        builder.HasMany(notification => notification.Deliveries).WithOne().HasForeignKey(delivery => delivery.NotificationId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(notification => notification.Deliveries).HasField("_deliveries").UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private static void MapIndexes(EntityTypeBuilder<UserNotification> builder)
    {
        builder.HasIndex(notification => notification.NotificationNumber).IsUnique();
        builder.HasIndex(notification => new { notification.RecipientUserId, notification.ReadOn, notification.CreatedOn }).IsDescending(false, false, true);
        builder.HasIndex(notification => new { notification.RecipientUserId, notification.LastOccurredOn }).IsDescending(false, true).HasFilter("[IsInApp] = 1 AND [DismissedOn] IS NULL");
        builder.HasIndex(notification => new { notification.RecipientUserId, notification.TypeCode, notification.GroupKey }, OpenGroupIndex)
            .IsUnique()
            .HasFilter("[GroupKey] IS NOT NULL AND [IsInApp] = 1 AND [ReadOn] IS NULL AND [DismissedOn] IS NULL");
    }
}
