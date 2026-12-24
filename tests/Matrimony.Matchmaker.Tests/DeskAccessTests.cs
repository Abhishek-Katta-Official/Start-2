using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Matchmaker.Tests;

public sealed class DeskAccessTests
{
    private readonly MatchmakerOffice office = new();

    [Fact]
    public async Task Matchmakers_list_only_their_own_members()
    {
        await office.ChooseAsync(office.Lakshmi);
        Assert.Single(await office.Desk.ListAsync(office.Lakshmi.UserId, null, CancellationToken.None));
        Assert.Empty(await office.Desk.ListAsync(office.Kiran.UserId, "mine", CancellationToken.None));
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => office.Desk.ListAsync(office.Lakshmi.UserId, "all", CancellationToken.None)));
    }

    [Fact]
    public async Task Another_matchmaker_cannot_open_the_member()
    {
        await office.ChooseAsync(office.Lakshmi);
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => office.Desk.OpenAsync(office.AsKiran, CancellationToken.None)));
    }

    [Fact]
    public async Task A_supervisor_of_another_branch_sees_nothing()
    {
        await office.ChooseAsync(office.Lakshmi);
        office.Platform.Scopes[office.Supervisor] = new StaffScope(false, [], [Guid.NewGuid()], null, null);
        Assert.Empty(await office.Desk.ListAsync(office.Supervisor, "all", CancellationToken.None));
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => office.Desk.OpenAsync(office.AsSupervisor, CancellationToken.None)));
    }

    [Fact]
    public async Task A_supervisor_sees_the_member_but_cannot_propose()
    {
        await office.ChooseAsync(office.Lakshmi);
        var detail = await office.Desk.OpenAsync(office.AsSupervisor, CancellationToken.None);
        Assert.False(detail.IsMine || detail.CanRecordPermission);
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => office.ProposeAsync(staff: office.AsSupervisor)));
    }

    [Fact]
    public async Task A_member_without_a_matchmaker_is_not_on_the_desk() =>
        Assert.Equal("matchmaker.not_found", await MatchmakerOffice.RefusalAsync(() => office.Desk.OpenAsync(office.AsSupervisor, CancellationToken.None)));
}
