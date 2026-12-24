using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Matchmaking;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Matchmaker.Tests;

public sealed class MatchmakerNotificationTests
{
    private readonly MatchmakerOffice office = new();

    [Fact]
    public async Task A_change_of_matchmaker_sends_one_message()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.DispatchAsync();
        await office.ChooseAsync(office.Kiran);
        await office.DispatchAsync();
        Assert.Equal([(NotificationTemplateCodes.MatchmakerAssigned, "Lakshmi P."), (NotificationTemplateCodes.MatchmakerAssigned, "Kiran V.")], ListSent());
        Assert.All(office.Platform.Notifications, notification => Assert.Equal((NotificationSourceModules.Matchmaker, "/matchmaker"), (notification.SourceModule, notification.DeepLink)));
    }

    [Fact]
    public async Task Only_a_recorded_permission_is_announced()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        await office.RecordAsync(office.AsLakshmi, DelegatedActions.ManageShortlist);
        await office.DispatchAsync();
        Assert.Equal([(NotificationTemplateCodes.MatchmakerAssigned, "Lakshmi P."), (NotificationTemplateCodes.MatchmakerPermissionRecorded, "Lakshmi P.")], ListSent());
    }

    [Fact]
    public async Task Leaving_the_bureau_is_announced_but_a_closed_membership_is_not()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.Assigner.ReleaseAsync(office.Member, office.Member, CancellationToken.None);
        await office.DispatchAsync();
        Assert.Contains((NotificationTemplateCodes.MatchmakerEnded, "Lakshmi P."), ListSent());
    }

    [Fact]
    public async Task A_stopped_membership_gets_no_message()
    {
        await office.ChooseAsync(office.Lakshmi);
        office.Platform.Statuses[office.Member] = "Closed";
        await office.DispatchAsync();
        Assert.Empty(office.Platform.Notifications);
    }

    private IReadOnlyList<(string, string)> ListSent() => office.Platform.Notifications.Select(notification => (notification.TypeCode, notification.Variables["displayName"])).ToList();
}
