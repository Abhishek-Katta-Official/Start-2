using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Tests;

public sealed class QuietHoursDeliveryTests
{
    private static readonly DateTimeOffset HalfPastElevenAtNight = DateTimeOffset.Parse("2026-12-19T23:30:00+05:30").ToUniversalTime();

    private static readonly DateTimeOffset SevenInTheMorning = DateTimeOffset.Parse("2026-12-20T07:00:00+05:30").ToUniversalTime();

    [Fact]
    public async Task Intake_DuringQuietHours_HoldsThePushAndShowsTheInAppItemAtOnce()
    {
        var fixture = await QueuePushAtNightAsync();

        await fixture.CreateWorker().RunAsync(CancellationToken.None);

        Assert.Empty(fixture.Dispatcher.Sent);
        Assert.Equal((NotificationDeliveryStatus.Queued, SevenInTheMorning), (fixture.PushDelivery.Status, fixture.PushDelivery.NextAttemptOn));
        Assert.Equal(NotificationDeliveryStatus.Delivered, fixture.Intake.Notifications.Notifications.Single().Deliveries.First().Status);
    }

    [Fact]
    public async Task Worker_AfterQuietHours_SendsTheHeldPush()
    {
        var fixture = await QueuePushAtNightAsync();
        fixture.Time.Now = SevenInTheMorning;

        await fixture.CreateWorker().RunAsync(CancellationToken.None);

        Assert.Single(fixture.Dispatcher.Sent);
    }

    [Fact]
    public async Task Worker_LateRunInsideQuietHours_DefersInsteadOfSending()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        fixture.Time.Now = HalfPastElevenAtNight;

        await fixture.CreateWorker().RunAsync(CancellationToken.None);

        Assert.Empty(fixture.Dispatcher.Sent);
        Assert.Equal((0, SevenInTheMorning), (fixture.PushDelivery.AttemptCount, fixture.PushDelivery.NextAttemptOn));
    }

    [Fact]
    public async Task Update_StoresTheQuietHours()
    {
        var fixture = new PreferenceServiceFixture();

        var response = await fixture.CreateService().UpdateMineAsync(NotificationTestData.RecipientUserId, WithQuietHours("21:00", "06:00", "Europe/London"), CancellationToken.None);

        Assert.Equal(("21:00", "06:00", "Europe/London"), (response.QuietHours.Start, response.QuietHours.End, response.QuietHours.TimeZoneId));
        Assert.Equal(("22:00", "07:00", "Asia/Kolkata"), (response.DefaultQuietHours.Start, response.DefaultQuietHours.End, response.DefaultQuietHours.TimeZoneId));
    }

    [Theory]
    [InlineData("22:00", "22:00", "Asia/Kolkata", NotificationErrorCodes.InvalidQuietHours)]
    [InlineData("late", "07:00", "Asia/Kolkata", NotificationErrorCodes.InvalidQuietHours)]
    [InlineData("22:00", "07:00", "Mars/Base", NotificationErrorCodes.InvalidTimeZone)]
    public async Task Update_InvalidQuietHours_IsRefused(string start, string end, string timeZoneId, string expectedCode)
    {
        var fixture = new PreferenceServiceFixture();

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => fixture.CreateService().UpdateMineAsync(NotificationTestData.RecipientUserId, WithQuietHours(start, end, timeZoneId), CancellationToken.None));

        Assert.Equal((expectedCode, 0), (exception.Code, fixture.Intake.UnitOfWork.SaveCount));
    }

    private static Task<DeliveryWorkerFixture> QueuePushAtNightAsync()
    {
        var fixture = new DeliveryWorkerFixture();
        fixture.Time.Now = HalfPastElevenAtNight;
        return fixture.WithQueuedPushAsync();
    }

    private static UpdateNotificationPreferencesRequest WithQuietHours(string start, string end, string timeZoneId) =>
        new(0, null, new QuietHoursRequest(true, start, end, timeZoneId));
}
