using Matrimony.Matchmaker.BusinessLogicServices.Services;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.Tests;

public sealed class AssignmentRepairTests
{
    [Fact]
    public async Task An_interrupted_choice_is_completed()
    {
        await using var office = new MatchmakerOffice();
        Want(office, office.Kiran.Id);
        await RepairAsync(office);
        Assert.Equal(office.Kiran.Id, Assert.Single(office.Store.Assignments).MatchmakerId);
        Assert.Empty(office.Platform.Corrections);
    }

    [Fact]
    public async Task A_change_that_is_still_running_is_left_alone()
    {
        await using var office = new MatchmakerOffice();
        Want(office, office.Kiran.Id, TimeSpan.FromMinutes(1));
        await RepairAsync(office);
        Assert.Empty(office.Store.Assignments);
    }

    [Fact]
    public async Task A_choice_that_is_no_longer_possible_is_taken_back()
    {
        await using var office = new MatchmakerOffice();
        office.Kiran.Apply(MatchmakerAction.Pause);
        Want(office, office.Kiran.Id);
        await RepairAsync(office);
        Assert.Null(office.Platform.Corrections[office.Member]);
    }

    [Fact]
    public async Task A_reassignment_the_member_record_has_not_heard_of_is_not_undone()
    {
        await using var office = new MatchmakerOffice();
        Want(office, office.Kiran.Id);
        await office.ChooseAsync(office.Lakshmi);
        office.Time.Now = office.Time.Now.AddHours(1);
        await RepairAsync(office);
        Assert.Equal((true, 0), (office.Store.Assignments.Single().IsActive, office.Platform.Corrections.Count));
    }

    [Fact]
    public async Task A_member_who_left_is_released()
    {
        await using var office = new MatchmakerOffice();
        await office.ChooseAsync(office.Lakshmi);
        await office.DispatchAsync();
        office.Time.Now = office.Time.Now.AddHours(1);
        await RepairAsync(office);
        Assert.False(office.Store.Assignments.Single().IsActive);
    }

    [Fact]
    public async Task One_busy_member_does_not_stop_the_others()
    {
        await using var office = new MatchmakerOffice();
        var other = WantTwoWithTheFirstBusy(office);
        office.Kiran.Apply(MatchmakerAction.Pause);
        await RepairAsync(office);
        Assert.Equal([other], office.Platform.Corrections.Keys);
    }

    private static Guid WantTwoWithTheFirstBusy(MatchmakerOffice office)
    {
        var other = Guid.NewGuid();
        Want(office, office.Kiran.Id);
        office.Platform.AssistedMembers.Add(office.Platform.AssistedMembers[0] with { MemberUserId = other });
        office.Platform.BusyMember = office.Member;
        return other;
    }

    private static void Want(MatchmakerOffice office, Guid matchmakerId, TimeSpan? age = null) =>
        office.Platform.AssistedMembers.Add(new AssistedMember(office.Member, matchmakerId, MatchmakerOffice.Branch, office.Time.Now - (age ?? TimeSpan.FromHours(1))));

    private static Task RepairAsync(MatchmakerOffice office) => office.Get<AssignmentRepairer>().RunAsync(CancellationToken.None);
}
