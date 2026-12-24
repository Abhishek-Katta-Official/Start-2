using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Tests;

public sealed class QuietHoursWindowTests
{
    private static readonly QuietHoursWindow Night = new(true, new TimeOnly(22, 0), new TimeOnly(7, 0), "Asia/Kolkata");

    [Theory]
    [InlineData("2026-12-19T23:30:00+05:30", "2026-12-20T07:00:00+05:30")]
    [InlineData("2026-12-20T03:15:00+05:30", "2026-12-20T07:00:00+05:30")]
    [InlineData("2026-12-19T22:00:00+05:30", "2026-12-20T07:00:00+05:30")]
    [InlineData("2026-12-20T07:00:00+05:30", "2026-12-20T07:00:00+05:30")]
    [InlineData("2026-12-19T21:59:00+05:30", "2026-12-19T21:59:00+05:30")]
    public void NextAllowedOn_AcrossMidnight_WaitsForTheEnd(string now, string expected)
    {
        Assert.Equal(DateTimeOffset.Parse(expected), Night.NextAllowedOn(DateTimeOffset.Parse(now).ToUniversalTime()));
    }

    [Fact]
    public void NextAllowedOn_WithinOneDay_EndsTheSameDay()
    {
        var afternoon = Night with { Start = new TimeOnly(13, 0), End = new TimeOnly(15, 0) };

        Assert.Equal(DateTimeOffset.Parse("2026-12-19T15:00:00+05:30"), afternoon.NextAllowedOn(DateTimeOffset.Parse("2026-12-19T13:30:00+05:30")));
        Assert.Equal(DateTimeOffset.Parse("2026-12-19T16:00:00+05:30"), afternoon.NextAllowedOn(DateTimeOffset.Parse("2026-12-19T16:00:00+05:30")));
    }

    [Fact]
    public void NextAllowedOn_WhenTurnedOff_IsNow()
    {
        Assert.Equal(DateTimeOffset.Parse("2026-12-19T23:30:00+05:30"), (Night with { IsEnabled = false }).NextAllowedOn(DateTimeOffset.Parse("2026-12-19T23:30:00+05:30")));
    }

    [Fact]
    public void NextAllowedOn_EndingInADaylightSavingGap_MovesToTheFirstValidMinute()
    {
        var newYork = new QuietHoursWindow(true, new TimeOnly(22, 0), new TimeOnly(2, 30), "America/New_York");

        Assert.Equal(DateTimeOffset.Parse("2027-03-14T03:00:00-04:00"), newYork.NextAllowedOn(DateTimeOffset.Parse("2027-03-14T01:00:00-05:00")));
    }

    [Fact]
    public void EnsureValid_RefusesEqualBounds()
    {
        Assert.Equal(NotificationErrorCodes.InvalidQuietHours, Assert.Throws<BusinessRuleException>(() => (Night with { End = Night.Start }).EnsureValid()).Code);
    }

    [Theory]
    [InlineData("Mars/Base")]
    [InlineData("India Standard Time")]
    [InlineData("")]
    public void EnsureValid_RefusesAnythingButAnIanaZone(string timeZoneId)
    {
        Assert.Equal(NotificationErrorCodes.InvalidTimeZone, Assert.Throws<BusinessRuleException>(() => (Night with { TimeZoneId = timeZoneId }).EnsureValid()).Code);
    }

    [Theory]
    [InlineData(NotificationCategory.Service, NotificationPriority.Normal, DeliveryChannel.Push, true)]
    [InlineData(NotificationCategory.Marketing, NotificationPriority.Low, DeliveryChannel.Sms, true)]
    [InlineData(NotificationCategory.Service, NotificationPriority.High, DeliveryChannel.WhatsApp, true)]
    [InlineData(NotificationCategory.Service, NotificationPriority.Urgent, DeliveryChannel.Push, false)]
    [InlineData(NotificationCategory.Security, NotificationPriority.High, DeliveryChannel.Push, false)]
    [InlineData(NotificationCategory.Transactional, NotificationPriority.Normal, DeliveryChannel.Sms, false)]
    [InlineData(NotificationCategory.Service, NotificationPriority.Normal, DeliveryChannel.Email, false)]
    [InlineData(NotificationCategory.Service, NotificationPriority.Normal, DeliveryChannel.InApp, false)]
    public void IsDeferrable_AppliesOnlyToInterruptingServiceAndMarketing(NotificationCategory category, NotificationPriority priority, DeliveryChannel channel, bool expected)
    {
        Assert.Equal(expected, QuietHoursRules.IsDeferrable(category, priority, channel));
    }
}
