using Matrimony.DataLayer.Conventions;
using Matrimony.Interest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class InterestReminderConfiguration : IEntityTypeConfiguration<InterestReminder>
{
    public void Configure(EntityTypeBuilder<InterestReminder> builder)
    {
        builder.ToTable("InterestReminders");
        builder.Property(reminder => reminder.ReminderType).StoreAsRequiredString(16);
        builder.Property(reminder => reminder.Status).StoreAsRequiredString(16);
        builder.HasIndex(reminder => new { reminder.Status, reminder.ScheduledOn });
        builder.HasIndex(reminder => new { reminder.InterestRequestId, reminder.ReminderType }).IsUnique().HasFilter(InterestStatusSql.ExpiryReminderFilter);
    }
}
