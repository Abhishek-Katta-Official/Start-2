using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.Tests.Fakes;

namespace Matrimony.Notification.Tests;

public sealed class NotificationDeliveryWorkerTests
{
    [Fact]
    public async Task Worker_SubmitsADueDeliveryAndCompletesTheNotification()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        await fixture.CreateWorker().RunAsync(CancellationToken.None);
        Assert.Equal((NotificationDeliveryStatus.Submitted, "msg-1", 1), (fixture.PushDelivery.Status, fixture.PushDelivery.ProviderMessageReference, fixture.PushDelivery.AttemptCount));
        Assert.Equal(UserNotificationStatus.Sent, fixture.Intake.Notifications.Notifications.Single().Status);
        Assert.Equal("Someone is interested in your profile.", Assert.Single(fixture.Dispatcher.Sent).Values["body"]);
    }

    [Fact]
    public async Task Worker_AfterTwoTransientFailures_SubmitsOnTheThirdAttempt()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        fixture.Dispatcher.Receipts.Enqueue(FakeDispatcher.Transient);
        fixture.Dispatcher.Receipts.Enqueue(FakeDispatcher.Transient);
        await DeliveryWorkerRunner.RunHourlyAsync(fixture, times: 3);
        Assert.Equal((NotificationDeliveryStatus.Submitted, 3), (fixture.PushDelivery.Status, fixture.PushDelivery.AttemptCount));
    }

    [Fact]
    public async Task Worker_TransientFailure_RequeuesWithBackoff()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        fixture.Dispatcher.Receipts.Enqueue(FakeDispatcher.Transient);
        await fixture.CreateWorker().RunAsync(CancellationToken.None);
        Assert.Equal((NotificationDeliveryStatus.Queued, DeliveryFailureKind.Transient, NotificationTestData.Now.AddSeconds(30)), (fixture.PushDelivery.Status, fixture.PushDelivery.FailureKind, fixture.PushDelivery.NextAttemptOn));
        Assert.Equal(UserNotificationStatus.Processing, fixture.Intake.Notifications.Notifications.Single().Status);
    }

    [Fact]
    public async Task Worker_PermanentFailure_FailsAtOnceAndWritesDeliveryFailed()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        fixture.Dispatcher.Receipts.Enqueue(FakeDispatcher.Permanent);
        await DeliveryWorkerRunner.RunHourlyAsync(fixture, times: 2);
        Assert.Equal((NotificationDeliveryStatus.Failed, DeliveryFailureCodes.InvalidRecipient, 1), (fixture.PushDelivery.Status, fixture.PushDelivery.FailureCode, fixture.PushDelivery.AttemptCount));
        Assert.Contains(fixture.Intake.Outbox.Messages, message => message.EventType == NotificationEventTypes.NotificationDeliveryFailed);
        Assert.Equal(UserNotificationStatus.PartiallySent, fixture.Intake.Notifications.Notifications.Single().Status);
    }

    [Fact]
    public async Task Worker_AfterSixTransientFailures_DeadLetters()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        foreach (var _ in Enumerable.Range(0, 7)) fixture.Dispatcher.Receipts.Enqueue(FakeDispatcher.Transient);
        await DeliveryWorkerRunner.RunHourlyAsync(fixture, times: 8);
        Assert.Equal((NotificationDeliveryStatus.Failed, DeliveryFailureCodes.MaxAttempts, 6), (fixture.PushDelivery.Status, fixture.PushDelivery.FailureCode, fixture.PushDelivery.AttemptCount));
    }

    [Fact]
    public async Task Worker_WhenTheDispatcherThrows_TreatsItAsTransient()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        fixture.Dispatcher.Throws = true;
        await fixture.CreateWorker().RunAsync(CancellationToken.None);
        Assert.Equal((NotificationDeliveryStatus.Queued, DeliveryFailureCodes.ProviderUnavailable), (fixture.PushDelivery.Status, fixture.PushDelivery.FailureCode));
    }
}
