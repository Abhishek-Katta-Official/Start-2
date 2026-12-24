using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.Tests.Fakes;

namespace Matrimony.Notification.Tests;

public sealed class DeliveryFailurePathTests
{
    [Fact]
    public async Task Worker_WhoseLeaseWasTakenOver_DoesNotOverwriteTheAcceptedSend()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        PlanTakeOver(fixture);

        await DeliveryWorkerRunner.RunHourlyAsync(fixture, times: 2);

        Assert.Equal((NotificationDeliveryStatus.Submitted, "winner", 1), (fixture.PushDelivery.Status, fixture.PushDelivery.ProviderMessageReference, fixture.PushDelivery.AttemptCount));
        Assert.Equal(2, fixture.Dispatcher.Sent.Count);
    }

    [Fact]
    public async Task Worker_WhenTheProviderCancelsOnItsOwnTimeout_TriesAgainLater()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        fixture.Dispatcher.BeforeAnswerAsync = _ => throw new TaskCanceledException("provider timed out");

        await fixture.CreateWorker().RunAsync(CancellationToken.None);

        AssertRequeued(fixture);
    }

    [Fact]
    public async Task Worker_WhenTheProviderNeverAnswers_StopsWaitingAndTriesAgainLater()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        (fixture.Dispatcher.BeforeAnswerAsync, fixture.Intake.Options.Retry.SendTimeoutSeconds) = (token => Task.Delay(Timeout.Infinite, token), 1);

        await fixture.CreateWorker().RunAsync(CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(30));

        AssertRequeued(fixture);
    }

    [Fact]
    public async Task Worker_WhenOneNotificationFails_StillSendsTheOthers()
    {
        var fixture = await new DeliveryWorkerFixture().WithQueuedPushAsync();
        await fixture.Intake.CreateIntake().ReceiveAsync(Guid.NewGuid(), NotificationTestData.NewInterest(null), CancellationToken.None);
        fixture.Deliveries.UnreadableNotificationId = fixture.Intake.Notifications.Notifications[0].Id;

        await fixture.CreateWorker().RunAsync(CancellationToken.None);

        Assert.Single(fixture.Dispatcher.Sent);
    }

    [Fact]
    public async Task Retention_KeepsAnOldGroupThatWasMergedRecently()
    {
        var fixture = new GroupingFixture();
        await fixture.ReceiveAsync(NotificationTestData.NewInterest());
        fixture.Worker.Time.Now = NotificationTestData.Now.AddDays(80);
        await fixture.ReceiveAsync(NotificationTestData.NewInterest());

        var hasExpired = NotificationRetentionRules.HasLastOccurredBefore(NotificationTestData.Now.AddDays(5)).Compile();

        Assert.False(hasExpired(Assert.Single(fixture.Notifications)));
    }

    private static void PlanTakeOver(DeliveryWorkerFixture fixture)
    {
        fixture.Dispatcher.Receipts.Enqueue(new NotificationReceipt("test", "winner", true));
        fixture.Dispatcher.Receipts.Enqueue(FakeDispatcher.Transient);
        fixture.Dispatcher.BeforeAnswerAsync = _ => fixture.Dispatcher.Sent.Count == 1 ? TakeOverAsync(fixture) : Task.CompletedTask;
    }

    private static async Task TakeOverAsync(DeliveryWorkerFixture fixture)
    {
        fixture.Time.Now = fixture.Time.Now.AddMinutes(3);
        await fixture.CreateWorker().RunAsync(CancellationToken.None);
    }

    private static void AssertRequeued(DeliveryWorkerFixture fixture) =>
        Assert.Equal((NotificationDeliveryStatus.Queued, DeliveryFailureCodes.ProviderUnavailable, 1), (fixture.PushDelivery.Status, fixture.PushDelivery.FailureCode, fixture.PushDelivery.AttemptCount));
}
