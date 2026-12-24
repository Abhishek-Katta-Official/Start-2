using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Matchmaker.Tests;

public sealed class MatchmakerRecordTests
{
    [Fact]
    public async Task A_supervisor_adds_a_matchmaker_members_can_choose()
    {
        await using var office = new MatchmakerOffice();
        var records = await AddAsync(office, Employ(office));
        var added = Assert.Single(records, record => record.DisplayName == "Anitha R.");
        Assert.Equal(("Active", 40), (added.Status, added.CapacityLimit));
        await office.ChooseAsync(office.Store.Staff.Single(item => item.Id == added.Id));
    }

    [Fact]
    public async Task One_person_has_one_open_record()
    {
        await using var office = new MatchmakerOffice();
        Assert.Equal("matchmaker.record_exists", await MatchmakerOffice.RefusalAsync(() => AddAsync(office, office.Kiran.UserId)));
    }

    [Fact]
    public async Task Someone_who_does_not_work_at_the_branch_is_refused()
    {
        await using var office = new MatchmakerOffice();
        Assert.Equal("matchmaker.not_branch_staff", await MatchmakerOffice.RefusalAsync(() => AddAsync(office, Guid.NewGuid())));
    }

    [Fact]
    public async Task A_paused_branch_gets_no_matchmakers()
    {
        await using var office = new MatchmakerOffice();
        office.Platform.OpenBranches.Clear();
        Assert.Equal("matchmaker.branch_unavailable", await MatchmakerOffice.RefusalAsync(() => AddAsync(office, Employ(office))));
    }

    [Fact]
    public async Task A_matchmaker_cannot_manage_records()
    {
        await using var office = new MatchmakerOffice();
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => office.Records.ChangeStatusAsync(office.Lakshmi.UserId, office.Kiran.Id, MatchmakerAction.Pause, new ChangeMatchmakerStatusRequest("On leave", 0), CancellationToken.None)));
    }

    [Fact]
    public async Task A_supervisor_of_another_branch_cannot_touch_the_record()
    {
        await using var office = new MatchmakerOffice();
        office.Platform.Scopes[office.Supervisor] = MatchmakerOffice.StaffScopeOf(Guid.NewGuid());
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => ChangeAsync(office, office.Kiran, MatchmakerAction.Pause)));
    }

    [Fact]
    public async Task A_paused_matchmaker_still_serves_current_members()
    {
        await using var office = new MatchmakerOffice();
        await office.ChooseAsync(office.Kiran);
        await office.GiveAsync("interest.send");
        await ChangeAsync(office, office.Kiran, MatchmakerAction.Pause);
        Assert.True(await office.CanAsync(office.Kiran, "interest.send"));
    }

    [Fact]
    public async Task A_paused_matchmaker_takes_no_new_members_until_resumed()
    {
        await using var office = new MatchmakerOffice();
        await ChangeAsync(office, office.Kiran, MatchmakerAction.Pause);
        await Assert.ThrowsAsync<BusinessRuleException>(() => office.ChooseAsync(office.Kiran));
        await ChangeAsync(office, office.Kiran, MatchmakerAction.Resume);
        await office.ChooseAsync(office.Kiran);
    }

    [Fact]
    public async Task A_matchmaker_with_members_cannot_be_archived()
    {
        await using var office = new MatchmakerOffice();
        await office.ChooseAsync(office.Kiran);
        Assert.Equal("matchmaker.members_open", await MatchmakerOffice.RefusalAsync(() => ChangeAsync(office, office.Kiran, MatchmakerAction.Archive)));
    }

    [Fact]
    public async Task An_archived_matchmaker_can_be_added_again()
    {
        await using var office = new MatchmakerOffice();
        await ChangeAsync(office, office.Kiran, MatchmakerAction.Archive);
        Assert.Equal(["Archived", "Active"], (await AddAsync(office, office.Kiran.UserId)).Where(record => record.UserId == office.Kiran.UserId).Select(record => record.Status));
    }

    [Fact]
    public async Task Every_change_is_in_the_history_with_its_reason()
    {
        await using var office = new MatchmakerOffice();
        await ChangeAsync(office, office.Kiran, MatchmakerAction.Pause);
        await office.Records.UpdateAsync(office.Supervisor, office.Kiran.Id, new UpdateMatchmakerRequest("Kiran Varma", "Telugu", 9, office.Kiran.Revision), CancellationToken.None);
        var history = await office.Records.ListHistoryAsync(office.Supervisor, office.Kiran.Id, CancellationToken.None);
        Assert.Equal([null, "On leave until May"], history.Select(entry => entry.Detail));
    }

    [Fact]
    public async Task An_old_copy_never_overwrites_a_new_one()
    {
        await using var office = new MatchmakerOffice();
        var seen = office.Kiran.Revision;
        await ChangeAsync(office, office.Kiran, MatchmakerAction.Pause);
        Assert.Equal("matchmaker.conflict", await MatchmakerOffice.RefusalAsync(() => office.Records.UpdateAsync(office.Supervisor, office.Kiran.Id, new UpdateMatchmakerRequest("Kiran Varma", "Telugu", 9, seen), CancellationToken.None)));
    }

    private static Guid Employ(MatchmakerOffice office)
    {
        var userId = Guid.NewGuid();
        office.Allow(userId, MatchmakerOffice.StaffScopeOf(MatchmakerOffice.Branch), MatchmakerPermissions.WorkspaceView);
        return userId;
    }

    private static Task<IReadOnlyList<MatchmakerRecordResponse>> AddAsync(MatchmakerOffice office, Guid userId) =>
        office.Records.CreateAsync(office.Supervisor, new CreateMatchmakerRequest(MatchmakerOffice.Branch, userId, "Anitha R.", "Telugu, Hindi", 6, 40), CancellationToken.None);

    private static Task<IReadOnlyList<MatchmakerRecordResponse>> ChangeAsync(MatchmakerOffice office, MatchmakerStaff matchmaker, MatchmakerAction action) =>
        office.Records.ChangeStatusAsync(office.Supervisor, matchmaker.Id, action, new ChangeMatchmakerStatusRequest("On leave until May", matchmaker.Revision), CancellationToken.None);
}
