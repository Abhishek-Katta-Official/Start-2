using Matrimony.Notification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Notification.Infrastructure.Persistence.Configurations;

public sealed class NotificationOutboxMessageConfiguration : IEntityTypeConfiguration<NotificationOutboxMessage>
{
    public void Configure(EntityTypeBuilder<NotificationOutboxMessage> builder)
    {
        builder.ToTable("NotificationOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.PayloadJson).HasMaxLength(UserNotification.MaximumPayloadLength).IsRequired();
        builder.Property(message => message.LastError).HasMaxLength(NotificationOutboxMessage.MaximumErrorLength);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
