using System.Text.Json;
using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.Notification.Domain.Enums;

namespace Matrimony.Notification.Tests;

public sealed class NotificationRealtimeRelayTests
{
    [Fact]
    public async Task Dispatch_CreatedNotification_PushesIdsAndCountsOnly()
    {
        var fixture = await new CentreFixture().WithAsync(NotificationTestData.NewInterest());

        await fixture.CreateDispatcher().DispatchAsync(CancellationToken.None);

        var (userId, message) = Assert.Single(fixture.Realtime.Published);
        Assert.Equal((NotificationTestData.RecipientUserId, RealtimeTopics.NotificationCreated), (userId, message.Topic));
        Assert.Equal(["category", "notificationId", "typeCode", "unreadCount"], JsonDocument.Parse(message.PayloadJson).RootElement.EnumerateObject().Select(property => property.Name).Order());
    }

    [Fact]
    public async Task Dispatch_AfterReading_PushesTheNewUnreadCount()
    {
        var fixture = await new CentreFixture().WithAsync(NotificationTestData.NewInterest());
        await fixture.CreateService().MarkReadAsync(NotificationTestData.RecipientUserId, fixture.Notifications.Single().Id, CancellationToken.None);

        await fixture.CreateDispatcher().DispatchAsync(CancellationToken.None);

        var last = fixture.Realtime.Published[^1].Message;
        Assert.Equal((RealtimeTopics.NotificationUnreadChanged, """{"unreadCount":0}"""), (last.Topic, last.PayloadJson));
    }

    [Fact]
    public async Task Dispatch_NotificationHiddenFromTheCentre_PushesNothing()
    {
        var fixture = new CentreFixture();
        fixture.Intake.Preferences.Add(PreferenceTestData.Choice(NotificationCategory.Service, DeliveryChannel.InApp, false));
        await fixture.WithAsync(NotificationTestData.NewInterest());

        await fixture.CreateDispatcher().DispatchAsync(CancellationToken.None);

        Assert.Empty(fixture.Realtime.Published);
    }

    [Fact]
    public async Task Dispatch_WhenTheHubFails_StillPublishesTheEventOnce()
    {
        var fixture = await new CentreFixture().WithAsync(NotificationTestData.NewInterest());
        fixture.Realtime.Throws = true;

        await fixture.CreateDispatcher().DispatchAsync(CancellationToken.None);

        Assert.Single(fixture.EventBus.Published);
        Assert.NotNull(Assert.Single(fixture.Intake.Outbox.Messages).PublishedOn);
    }
}
