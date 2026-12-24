using Matrimony.DataLayer.Conventions;
using Matrimony.Notification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Notification.Infrastructure.Persistence.Configurations;

public sealed class NotificationPreferenceConfiguration : IEntityTypeConfiguration<NotificationPreference>
{
    public void Configure(EntityTypeBuilder<NotificationPreference> builder)
    {
        builder.ToTable("NotificationPreferences");
        builder.Property(preference => preference.Category).StoreAsRequiredString(20);
        builder.Property(preference => preference.Channel).StoreAsRequiredString(20);
        builder.HasIndex(preference => new { preference.UserId, preference.Category, preference.Channel }).IsUnique();
    }
}
