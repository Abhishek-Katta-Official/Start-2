using Matrimony.Notification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Notification.Infrastructure.Persistence.Configurations;

public sealed class NotificationRecipientSettingConfiguration : IEntityTypeConfiguration<NotificationRecipientSetting>
{
    public void Configure(EntityTypeBuilder<NotificationRecipientSetting> builder)
    {
        builder.ToTable("NotificationRecipientSettings");
        builder.Property(setting => setting.TimeZoneId).HasMaxLength(NotificationRecipientSetting.MaximumTimeZoneLength).IsRequired();
        builder.HasIndex(setting => setting.UserId).IsUnique();
    }
}
