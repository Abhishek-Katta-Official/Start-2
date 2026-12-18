using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public sealed class NotificationIntakeTemplateTests
{
    private const string InterestReceived = "interest.received";

    [Fact]
    public async Task Intake_WithPublishedInAppTemplate_StoresRenderedTextAndVersion()
    {
        var fixture = new NotificationIntakeFixture();
        fixture.Templates.Templates.Add(TemplateTestData.Published(InterestReceived, DeliveryChannel.InApp, version: 3));
        await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(variables: Variables("Priya")), CancellationToken.None);
        var notification = Assert.Single(fixture.Notifications.Notifications);
        Assert.Equal(("You have a new interest", "Priya is interested in your profile.", InterestReceived, (int?)3), (notification.Title, notification.Body, notification.TemplateCode, notification.TemplateVersion));
    }

    [Fact]
    public async Task Intake_WithOnlyDraftTemplates_FailsTheExternalDeliveryAndUsesFallbackInApp()
    {
        var fixture = NotificationIntakeFixture.WithChannels("InApp", "Push");
        fixture.Templates.Templates.AddRange([TemplateTestData.Draft(InterestReceived, DeliveryChannel.InApp), TemplateTestData.Draft(InterestReceived, DeliveryChannel.Push)]);
        await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(), CancellationToken.None);
        var notification = Assert.Single(fixture.Notifications.Notifications);
        var push = notification.Deliveries.Single(delivery => delivery.Channel == DeliveryChannel.Push);
        Assert.Equal((NotificationDeliveryStatus.Failed, NotificationOutcomeCodes.TemplateNotPublished, (int?)null, "You have a new interest"), (push.Status, push.FailureCode, notification.TemplateVersion, notification.Title));
    }

    [Fact]
    public async Task Intake_WithPublishedPushTemplate_QueuesLockScreenSafeText()
    {
        var fixture = new NotificationIntakeFixture();
        fixture.Options.Channels.Enabled = ["InApp", "Push"];
        fixture.Templates.Templates.Add(TemplateTestData.Published(InterestReceived, DeliveryChannel.Push));
        await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(variables: Variables("Priya")), CancellationToken.None);
        var push = Assert.Single(Assert.Single(fixture.Notifications.Notifications).Deliveries, delivery => delivery.Channel == DeliveryChannel.Push);
        Assert.Equal((NotificationDeliveryStatus.Queued, "Someone is interested in your profile."), (push.Status, push.RenderedBody));
    }

    [Fact]
    public async Task Intake_WithVariableOutsideTheType_IsRejected()
    {
        var fixture = new NotificationIntakeFixture();
        var variables = new Dictionary<string, string> { ["interestId"] = "x", ["phoneNumber"] = "9000000000" };
        var entry = await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(variables: variables), CancellationToken.None);
        Assert.Equal((InboxProcessingStatus.Rejected, NotificationOutcomeCodes.UnknownVariable), (entry.ProcessingStatus, entry.Outcome));
        Assert.Empty(fixture.Notifications.Notifications);
    }

    private static Dictionary<string, string> Variables(string displayName) => new() { ["interestId"] = "019b0000-0000-7000-8000-00000000c001", ["displayName"] = displayName };
}
