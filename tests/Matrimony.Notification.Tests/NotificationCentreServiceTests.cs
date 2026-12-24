using Matrimony.Notification.BusinessLogicServices.Helpers;
using Matrimony.Notification.Domain.Rules;
using Matrimony.Notification.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Notification.Tests;

public sealed class NotificationCentreServiceTests
{
    private static readonly Guid UserId = NotificationTestData.RecipientUserId;

    [Fact]
    public async Task ListMine_PagesNewestFirstWithoutRepeating()
    {
        var fixture = await new CentreFixture().WithAsync([.. Enumerable.Range(0, 5).Select(_ => NotificationTestData.NewInterest(null))]);
        var service = fixture.CreateService();

        var first = await service.ListMineAsync(UserId, new NotificationListRequest(Limit: 2), CancellationToken.None);
        var second = await service.ListMineAsync(UserId, new NotificationListRequest(Limit: 3, Before: first.NextCursor), CancellationToken.None);

        Assert.Equal(fixture.Notifications.Select(item => item.Id).Reverse(), first.Items.Concat(second.Items).Select(item => item.Id));
        Assert.Equal((5, (string?)null), (first.UnreadCount, second.NextCursor));
    }

    [Fact]
    public async Task ListMine_FiltersByCategory()
    {
        var fixture = await new CentreFixture().WithAsync(NotificationTestData.NewInterest(), PasswordChanged());

        var page = await fixture.CreateService().ListMineAsync(UserId, new NotificationListRequest("security"), CancellationToken.None);

        Assert.Equal("identity.password_changed", Assert.Single(page.Items).TypeCode);
    }

    [Theory]
    [InlineData("yesterday")]
    [InlineData("99999999999999999999-019b00000000700080000000000000a1")]
    [InlineData("638000000000000000-not-an-id")]
    public async Task ListMine_WithABrokenCursor_IsRefused(string cursor)
    {
        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => new CentreFixture().CreateService().ListMineAsync(UserId, new NotificationListRequest(Before: cursor), CancellationToken.None));

        Assert.Equal(NotificationErrorCodes.InvalidCursor, exception.Code);
    }

    [Fact]
    public async Task AnotherMembersNotification_IsNotFoundForEveryAction()
    {
        var fixture = await new CentreFixture().WithAsync(NotificationTestData.NewInterest());
        var (service, id, stranger) = (fixture.CreateService(), fixture.Notifications.Single().Id, Guid.NewGuid());

        Func<Task>[] attempts = [() => service.FindMineAsync(stranger, id, CancellationToken.None), () => service.MarkReadAsync(stranger, id, CancellationToken.None), () => service.DismissAsync(stranger, id, CancellationToken.None)];

        foreach (var attempt in attempts) Assert.Equal(NotificationErrorCodes.NotFound, (await Assert.ThrowsAsync<BusinessRuleException>(attempt)).Code);
        Assert.Null(fixture.Notifications.Single().ReadOn);
    }

    [Fact]
    public async Task MarkRead_Twice_ChangesItOnce()
    {
        var fixture = await new CentreFixture().WithAsync(NotificationTestData.NewInterest());
        var id = fixture.Notifications.Single().Id;

        await fixture.CreateService().MarkReadAsync(UserId, id, CancellationToken.None);
        var response = await fixture.CreateService().MarkReadAsync(UserId, id, CancellationToken.None);

        Assert.Equal(0, response.UnreadCount);
        Assert.Single(fixture.Intake.Outbox.Messages, message => message.EventType == NotificationEventTypes.NotificationsRead);
    }

    [Fact]
    public async Task Dismiss_LeavesTheListAndCountsAsRead()
    {
        var fixture = await new CentreFixture().WithAsync(NotificationTestData.NewInterest());

        await fixture.CreateService().DismissAsync(UserId, fixture.Notifications.Single().Id, CancellationToken.None);
        var page = await fixture.CreateService().ListMineAsync(UserId, new NotificationListRequest(), CancellationToken.None);

        Assert.Equal((0, 0), (page.Items.Count, page.UnreadCount));
        Assert.NotNull(fixture.Notifications.Single().ReadOn);
    }

    [Fact]
    public async Task MarkAllRead_LeavesWhatArrivedAfterTheMoment()
    {
        var fixture = await new CentreFixture().WithAsync(NotificationTestData.NewInterest(null), NotificationTestData.NewInterest(null), NotificationTestData.NewInterest(null));
        var upTo = fixture.Notifications[1].LastOccurredOn;

        var response = await fixture.CreateService().MarkAllReadAsync(UserId, new MarkNotificationsReadRequest(upTo), CancellationToken.None);

        Assert.Equal(1, response.UnreadCount);
        Assert.Null(fixture.Notifications[2].ReadOn);
    }

    [Fact]
    public async Task MarkAllRead_WithMoreThanOneBatch_ReadsThemAll()
    {
        var fixture = await new CentreFixture().WithAsync([.. Enumerable.Range(0, NotificationReadMarker.BatchSize + 1).Select(_ => NotificationTestData.NewInterest(null))]);

        var response = await fixture.CreateService().MarkAllReadAsync(UserId, new MarkNotificationsReadRequest(), CancellationToken.None);

        Assert.Equal((0, 2), (response.UnreadCount, fixture.Intake.Outbox.Messages.Count(message => message.EventType == NotificationEventTypes.NotificationsRead)));
    }

    [Fact]
    public async Task MarkAllRead_InOneCategory_LeavesTheOthers()
    {
        var fixture = await new CentreFixture().WithAsync(NotificationTestData.NewInterest(), PasswordChanged());

        await fixture.CreateService().MarkAllReadAsync(UserId, new MarkNotificationsReadRequest(Category: "Service"), CancellationToken.None);

        Assert.Equal("identity.password_changed", Assert.Single(fixture.Notifications, item => item.ReadOn is null).TypeCode);
    }

    [Fact]
    public async Task ReadGroup_IsClosedSoTheNextRequestStartsANewItem()
    {
        var fixture = await new CentreFixture().WithAsync(NotificationTestData.NewInterest(), NotificationTestData.NewInterest());
        await fixture.CreateService().MarkReadAsync(UserId, fixture.Notifications.Single().Id, CancellationToken.None);

        await fixture.WithAsync(NotificationTestData.NewInterest());

        Assert.Equal([2, 1], fixture.Notifications.Select(item => item.GroupCount));
    }

    private static SharedKernel.Notifications.NotificationRequest PasswordChanged() =>
        new("identity", Guid.NewGuid(), UserId, "identity.password_changed", new Dictionary<string, string>(), "/account", null, null, null, NotificationTestData.Now);
}
