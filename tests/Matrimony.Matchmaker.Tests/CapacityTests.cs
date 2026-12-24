using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Matchmaker.Tests;

public sealed class CapacityTests
{
    private readonly MatchmakerOffice office = new();

    [Fact]
    public async Task A_full_matchmaker_is_refused_but_keeps_current_members()
    {
        await LimitAsync(1);
        await office.ChooseAsync(office.Lakshmi);
        await office.ChooseAsync(office.Lakshmi);
        Assert.Equal("matchmaker.capacity_reached", await MatchmakerOffice.RefusalAsync(() => office.ChooseAsync(office.Lakshmi, Guid.NewGuid())));
    }

    [Fact]
    public async Task Every_new_member_touches_the_matchmaker_so_parallel_choices_conflict()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.ChooseAsync(office.Lakshmi);
        await office.ChooseAsync(office.Lakshmi, Guid.NewGuid());
        Assert.Equal(2, office.Lakshmi.AssignmentRevision);
    }

    [Fact]
    public async Task Raising_the_limit_makes_room_and_is_recorded_without_a_member()
    {
        await LimitAsync(1);
        await office.ChooseAsync(office.Lakshmi);
        var workload = await office.Workload.ChangeCapacityAsync(office.Supervisor, office.Lakshmi.Id, new ChangeCapacityRequest(2), CancellationToken.None);
        await office.ChooseAsync(office.Lakshmi, Guid.NewGuid());
        Assert.Equal((1, 2), (workload.Single(item => item.MatchmakerId == office.Lakshmi.Id).ActiveCount, workload.Single(item => item.MatchmakerId == office.Lakshmi.Id).CapacityLimit));
        Assert.Contains(office.Store.Activities, activity => activity is { Action: MatchmakerActivityActions.CapacityChanged, MemberUserId: null, Detail: "1 to 2" });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(501)]
    public async Task Limits_outside_the_range_are_refused(int limit) =>
        Assert.Equal("matchmaker.capacity_invalid", await MatchmakerOffice.RefusalAsync(() => LimitAsync(limit)));

    [Fact]
    public async Task Only_supervisors_of_the_branch_change_limits()
    {
        office.Platform.Scopes[office.Supervisor] = new StaffScope(false, [], [Guid.NewGuid()], null, null);
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => LimitAsync(5)));
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => office.Workload.ListAsync(office.Lakshmi.UserId, CancellationToken.None)));
        Assert.Empty(await office.Workload.ListAsync(office.Supervisor, CancellationToken.None));
    }

    [Fact]
    public async Task The_listing_shows_who_has_room()
    {
        await LimitAsync(1);
        await office.ChooseAsync(office.Lakshmi);
        var listing = await office.Get<IMatchmakerStaffService>().ListActiveAsync(MatchmakerOffice.Branch, CancellationToken.None);
        Assert.Equal((false, true), (listing.Single(item => item.Id == office.Lakshmi.Id).HasRoom, listing.Single(item => item.Id == office.Kiran.Id).HasRoom));
    }

    private Task LimitAsync(int limit) => office.Workload.ChangeCapacityAsync(office.Supervisor, office.Lakshmi.Id, new ChangeCapacityRequest(limit), CancellationToken.None);
}
