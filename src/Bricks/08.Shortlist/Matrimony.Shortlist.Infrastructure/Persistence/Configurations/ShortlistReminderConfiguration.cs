using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Shortlist.Infrastructure.Persistence.Configurations;

public sealed class ShortlistReminderConfiguration : IEntityTypeConfiguration<ShortlistReminder>
{
    public void Configure(EntityTypeBuilder<ShortlistReminder> builder)
    {
        builder.ToTable("ShortlistReminders");
        ConfigureColumns(builder);
        builder.Ignore(reminder => reminder.IsOpen);
        builder.HasOne<ShortlistEntry>().WithMany().HasForeignKey(reminder => reminder.ShortlistEntryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(reminder => new { reminder.Status, reminder.RemindAtUtc });
        builder.HasIndex(reminder => new { reminder.OwnerUserId, reminder.Status });
    }

    private static void ConfigureColumns(EntityTypeBuilder<ShortlistReminder> builder)
    {
        builder.Property(reminder => reminder.ReminderType).HasConversion<string>().HasMaxLength(30);
        builder.Property(reminder => reminder.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(reminder => reminder.Title).HasMaxLength(ShortlistReminderRules.TitleMaxLength).IsRequired();
        builder.Property(reminder => reminder.Description).HasMaxLength(ShortlistReminderRules.DescriptionMaxLength);
        builder.Property(reminder => reminder.TimeZoneId).HasMaxLength(ShortlistReminderRules.TimeZoneMaxLength).IsRequired();
    }
}
