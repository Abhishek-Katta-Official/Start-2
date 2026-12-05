using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Rules;

namespace Matrimony.Shortlist.Tests;

public sealed class ShortlistReminderTests
{
    private static ShortlistReminder Schedule(DateTimeOffset remindAt, string? timeZoneId = null) =>
        ShortlistReminder.Schedule(ShortlistTestData.CreateEntry(), ShortlistTestData.OwnerUserId, ShortlistTestData.CreateReminderDraft(remindAt, timeZoneId), ShortlistTestData.Now);

    [Fact]
    public void A_reminder_in_the_past_is_rejected()
    {
        var error = Assert.Throws<BusinessRuleException>(() => Schedule(ShortlistTestData.Now.AddMinutes(-1)));
        Assert.Equal("shortlist.invalid_reminder_date", error.Code);
    }

    [Fact]
    public void A_new_reminder_is_scheduled_in_utc_with_the_default_time_zone()
    {
        var reminder = Schedule(new DateTimeOffset(2026, 12, 6, 9, 0, 0, TimeSpan.FromHours(5.5)));
        Assert.Equal((ShortlistReminderStatus.Scheduled, ShortlistReminderRules.DefaultTimeZoneId, TimeSpan.Zero), (reminder.Status, reminder.TimeZoneId, reminder.RemindAtUtc.Offset));
    }

    [Fact]
    public void An_unknown_time_zone_is_rejected()
    {
        Assert.Throws<BusinessRuleException>(() => Schedule(ShortlistTestData.Now.AddDays(1), "Mars/Olympus"));
    }

    [Fact]
    public void A_reminder_is_sent_only_once()
    {
        var reminder = Schedule(ShortlistTestData.Now.AddDays(1));
        reminder.MarkSent(ShortlistTestData.Now.AddDays(1));
        Assert.Throws<BusinessRuleException>(() => reminder.MarkSent(ShortlistTestData.Now.AddDays(1)));
    }

    [Fact]
    public void A_sent_reminder_can_be_completed_but_not_cancelled_afterwards()
    {
        var reminder = Schedule(ShortlistTestData.Now.AddDays(1));
        reminder.MarkSent(ShortlistTestData.Now.AddDays(1));
        reminder.Complete(ShortlistTestData.Now.AddDays(2));
        Assert.False(reminder.IsOpen);
        Assert.Throws<BusinessRuleException>(() => reminder.Cancel(ShortlistTestData.Now.AddDays(2)));
    }

    [Fact]
    public void Rescheduling_a_sent_reminder_schedules_it_again()
    {
        var reminder = Schedule(ShortlistTestData.Now.AddDays(1));
        reminder.MarkSent(ShortlistTestData.Now.AddDays(1));
        reminder.Reschedule(ShortlistTestData.CreateReminderDraft(ShortlistTestData.Now.AddDays(3)), ShortlistTestData.Now.AddDays(1));
        Assert.Equal((ShortlistReminderStatus.Scheduled, (DateTimeOffset?)null), (reminder.Status, reminder.SentOn));
    }
}
