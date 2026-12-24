using Matrimony.Notification.Domain.Enums;
using Matrimony.Notification.Domain.Rules;

namespace Matrimony.Notification.Tests;

public sealed class NotificationGroupingTests
{
    [Fact]
    public async Task Intake_SameGroupWhileUnread_MergesIntoOneItemMovedToTheTop()
    {
        var fixture = new GroupingFixture();
        await fixture.ReceiveAndSendAsync(2, () => NotificationTestData.NewInterest());
        fixture.Worker.Time.Now = NotificationTestData.Now.AddMinutes(5);

        var entry = await fixture.ReceiveAsync(NotificationTestData.NewInterest());

        var notification = Assert.Single(fixture.Notifications);
        Assert.Equal((3, "You have 3 new interests", fixture.Worker.Time.Now, notification.Id), (notification.GroupCount, notification.Title, notification.LastOccurredOn, entry.MergedIntoNotificationId));
    }

    [Fact]
    public async Task Intake_Merge_AnnouncesTheSameNotificationAgain()
    {
        var fixture = new GroupingFixture();

        await fixture.ReceiveAndSendAsync(2, () => NotificationTestData.NewInterest());

        Assert.Equal(2, fixture.Worker.Intake.Outbox.Messages.Count(message => message.NotificationId == fixture.Notifications.Single().Id));
    }

    [Fact]
    public async Task Intake_WithoutAGroupKeyOrForAnotherConversation_StartsItsOwnItem()
    {
        var fixture = new GroupingFixture();

        await fixture.ReceiveAndSendAsync(2, () => NotificationTestData.NewInterest(null));
        await fixture.ReceiveAndSendAsync(1, () => NotificationTestData.NewChatMessage("a"));
        await fixture.ReceiveAndSendAsync(1, () => NotificationTestData.NewChatMessage("b"));

        Assert.Equal([1, 1, 1, 1], fixture.Notifications.Select(notification => notification.GroupCount));
    }

    [Fact]
    public async Task Intake_FourthInterestInAnHour_IsCappedOutsideTheAppButStillCounted()
    {
        var fixture = new GroupingFixture();

        await fixture.ReceiveAndSendAsync(4, () => NotificationTestData.NewInterest());

        var notification = Assert.Single(fixture.Notifications);
        Assert.Equal((3, 4, UserNotificationStatus.Sent), (fixture.Worker.Dispatcher.Sent.Count, notification.GroupCount, notification.Status));
        Assert.Equal(DeliveryFailureCodes.RateCapped, Assert.Single(notification.Deliveries, delivery => delivery.Status == NotificationDeliveryStatus.Suppressed).FailureCode);
    }

    [Fact]
    public async Task Intake_AfterTheHour_SendsOutsideTheAppAgain()
    {
        var fixture = new GroupingFixture();
        await fixture.ReceiveAndSendAsync(4, () => NotificationTestData.NewInterest());
        fixture.Worker.Time.Now = NotificationTestData.Now.AddHours(1);

        await fixture.ReceiveAndSendAsync(1, () => NotificationTestData.NewInterest());

        Assert.Equal(4, fixture.Worker.Dispatcher.Sent.Count);
    }

    [Fact]
    public async Task Intake_ChatCap_CountsEachConversationSeparately()
    {
        var fixture = new GroupingFixture();

        await fixture.ReceiveAndSendAsync(2, () => NotificationTestData.NewChatMessage("a"));
        await fixture.ReceiveAndSendAsync(1, () => NotificationTestData.NewChatMessage("b"));

        Assert.Equal(2, fixture.Worker.Dispatcher.Sent.Count);
    }

    [Fact]
    public async Task Intake_MergeWhileAPushIsStillWaiting_RefreshesItInsteadOfQueuingAnother()
    {
        var fixture = new GroupingFixture();
        await fixture.ReceiveAsync(NotificationTestData.NewInterest());

        await fixture.ReceiveAsync(NotificationTestData.NewInterest());

        Assert.Equal("You have 2 new interests", fixture.Worker.PushDelivery.RenderedSubject);
    }

    [Fact]
    public async Task Intake_LosingAGroupRace_RetriesAndMerges()
    {
        var fixture = new GroupingFixture();
        await fixture.ReceiveAsync(NotificationTestData.NewInterest());
        fixture.Worker.Intake.UnitOfWork.ConflictsBeforeSuccess.Enqueue(() => fixture.Worker.Intake.Inbox.Entries.Clear());

        var entry = await fixture.ReceiveAsync(NotificationTestData.NewInterest());

        Assert.Equal(fixture.Notifications.Single().Id, entry.MergedIntoNotificationId);
    }

    [Fact]
    public async Task Worker_ChangeDuringTheSend_SavesTheResultWithoutSendingTwice()
    {
        var fixture = new GroupingFixture();
        await fixture.ReceiveAsync(NotificationTestData.NewInterest());
        fixture.Worker.Dispatcher.OnSend = () => fixture.Worker.Intake.UnitOfWork.ConflictsBeforeSuccess.Enqueue(() => { });

        await fixture.Worker.CreateWorker().RunAsync(CancellationToken.None);

        Assert.Single(fixture.Worker.Dispatcher.Sent);
        Assert.Equal((NotificationDeliveryStatus.Submitted, 2), (fixture.Worker.PushDelivery.Status, fixture.Worker.Intake.UnitOfWork.SaveCount - 1));
    }
}
