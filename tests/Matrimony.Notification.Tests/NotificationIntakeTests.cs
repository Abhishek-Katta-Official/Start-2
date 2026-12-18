using Matrimony.Notification.BusinessLogicServices.Services;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public sealed class NotificationIntakeTests
{
    [Fact]
    public async Task Intake_StoresOneNotificationWithOneDeliveryPerResolvedChannel()
    {
        var fixture = new NotificationIntakeFixture();
        fixture.Options.Channels.Enabled = ["InApp", "Email", "Push"];
        var entry = await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(), CancellationToken.None);
        var notification = Assert.Single(fixture.Notifications.Notifications);
        Assert.Equal([DeliveryChannel.InApp, DeliveryChannel.Push], notification.Deliveries.Select(delivery => delivery.Channel));
        Assert.Equal((InboxProcessingStatus.Processed, notification.Id, "NTF-000001"), (entry.ProcessingStatus, entry.NotificationId, notification.NotificationNumber));
    }

    [Fact]
    public async Task Intake_WithQueuedExternalDelivery_KeepsTheNotificationPending()
    {
        var fixture = new NotificationIntakeFixture();
        fixture.Options.Channels.Enabled = ["InApp", "Push"];
        fixture.Templates.Templates.Add(TemplateTestData.Published("interest.received", DeliveryChannel.Push));
        await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(), CancellationToken.None);
        var notification = Assert.Single(fixture.Notifications.Notifications);
        Assert.Equal(UserNotificationStatus.Pending, notification.Status);
    }

    [Fact]
    public async Task Intake_InAppOnly_IsSentAtOnceAndPublishesNotificationCreated()
    {
        var fixture = new NotificationIntakeFixture();
        await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(), CancellationToken.None);
        var notification = Assert.Single(fixture.Notifications.Notifications);
        Assert.Equal(UserNotificationStatus.Sent, notification.Status);
        Assert.Equal(NotificationEventTypes.NotificationCreated, Assert.Single(fixture.Outbox.Messages).EventType);
        Assert.Contains(NotificationOutboxDispatcher.JobName, fixture.Scheduler.EnqueuedJobs);
    }

    [Fact]
    public async Task Intake_SameSourceIdentityTwice_StoresOneNotificationAndCountsTheDuplicate()
    {
        var fixture = new NotificationIntakeFixture();
        var intake = fixture.CreateIntake();
        await intake.ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(), CancellationToken.None);
        var entry = await intake.ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(), CancellationToken.None);
        Assert.Single(fixture.Notifications.Notifications);
        Assert.Equal(1, entry.DuplicateCount);
    }

    [Fact]
    public async Task Intake_DuplicateRaceAtSave_IsAcknowledgedWithoutThrowing()
    {
        var fixture = new NotificationIntakeFixture();
        fixture.UnitOfWork.FailsAsDuplicate = true;
        var entry = await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.InterestReceived(), CancellationToken.None);
        Assert.Equal(1, entry.DuplicateCount);
        Assert.Empty(fixture.Scheduler.EnqueuedJobs);
    }

    [Theory]
    [InlineData("identity.otp", "/interests", NotificationOutcomeCodes.UnknownType)]
    [InlineData("interest.received", "/admin/users", NotificationOutcomeCodes.InvalidDeepLink)]
    [InlineData("interest.received", "https://evil.example/interests", NotificationOutcomeCodes.InvalidDeepLink)]
    public async Task Intake_RefusedRequest_IsRejectedWithItsCodeAndStoresNothing(string typeCode, string deepLink, string expectedOutcome)
    {
        var fixture = new NotificationIntakeFixture();
        var request = NotificationTestData.InterestReceived(deepLink: deepLink).WithType(typeCode);
        var entry = await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), request, CancellationToken.None);
        Assert.Equal((InboxProcessingStatus.Rejected, expectedOutcome), (entry.ProcessingStatus, entry.Outcome));
        Assert.Empty(fixture.Notifications.Notifications);
        Assert.Empty(fixture.Outbox.Messages);
    }

    [Fact]
    public async Task Intake_OversizedPayload_IsRejected()
    {
        var fixture = new NotificationIntakeFixture();
        var request = NotificationTestData.InterestReceived(variables: new Dictionary<string, string> { ["interestId"] = new string('x', 4100) });
        var entry = await fixture.CreateIntake().ReceiveAsync(Guid.NewGuid(), request, CancellationToken.None);
        Assert.Equal(NotificationOutcomeCodes.PayloadTooLarge, entry.Outcome);
    }
}
