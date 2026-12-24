using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.Tests;

public sealed class DelegationTests
{
    private readonly MatchmakerOffice office = new();

    [Fact]
    public async Task Nothing_is_allowed_until_the_member_gives_permission()
    {
        await office.ChooseAsync(office.Lakshmi);
        Assert.False(await office.CanAsync(office.Lakshmi, DelegatedActions.SendInterests));
    }

    [Fact]
    public async Task Only_the_assigned_matchmaker_may_do_only_the_chosen_actions()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        Assert.True(await office.CanAsync(office.Lakshmi, DelegatedActions.SendInterests));
        Assert.False(await office.CanAsync(office.Lakshmi, DelegatedActions.ManageShortlist));
        Assert.False(await office.CanAsync(office.Kiran, DelegatedActions.SendInterests));
    }

    [Fact]
    public async Task Withdrawing_stops_the_matchmaker_at_once()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        var service = await office.Service.WithdrawPermissionAsync(office.Self, CancellationToken.None);
        Assert.Null(service.Permission);
        Assert.False(await office.CanAsync(office.Lakshmi, DelegatedActions.SendInterests));
    }

    [Fact]
    public async Task Permission_ends_after_its_days_even_before_the_upkeep_runs()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        office.Time.Now += TimeSpan.FromDays(30);
        Assert.False(await office.CanAsync(office.Lakshmi, DelegatedActions.SendInterests));
        Assert.Null((await office.Service.OpenAsync(office.Self, CancellationToken.None)).Permission);
    }

    [Theory]
    [InlineData("Suspended")]
    [InlineData("Closed")]
    public async Task A_stopped_membership_stops_the_matchmaker(string status)
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        office.Platform.Statuses[office.Member] = status;
        Assert.False(await office.CanAsync(office.Lakshmi, DelegatedActions.SendInterests));
    }

    [Fact]
    public async Task An_archived_matchmaker_may_do_nothing()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        office.Lakshmi.Apply(MatchmakerAction.Archive);
        Assert.False(await office.CanAsync(office.Lakshmi, DelegatedActions.SendInterests));
    }

    [Fact]
    public async Task Changing_a_permission_keeps_the_earlier_record()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        var service = await office.GiveAsync(DelegatedActions.ManageShortlist);
        Assert.Equal([DelegatedActions.ManageShortlist], service.Permission!.Actions);
        Assert.Equal([MatchmakerDelegationStatus.Replaced, MatchmakerDelegationStatus.Active], office.Store.Delegations.Select(delegation => delegation.Status));
    }

    [Fact]
    public async Task The_assigned_matchmaker_records_what_the_member_allowed()
    {
        await office.ChooseAsync(office.Lakshmi);
        var detail = await office.RecordAsync(office.AsLakshmi, DelegatedActions.AnswerInterests);
        Assert.Equal(("Phone", "Agreed on the phone", office.Lakshmi.UserId.ToString("N")), (detail.Permission!.Method, detail.Permission.Note, detail.Permission.RecordedByName));
        Assert.True(await office.CanAsync(office.Lakshmi, DelegatedActions.AnswerInterests));
    }

    [Fact]
    public async Task After_the_member_withdrew_only_the_member_can_give_it_again()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        await office.Service.WithdrawPermissionAsync(office.Self, CancellationToken.None);
        Assert.False((await office.Desk.OpenAsync(office.AsLakshmi, CancellationToken.None)).CanRecordPermission);
        Assert.Equal("matchmaker.permission_withdrawn", await MatchmakerOffice.RefusalAsync(() => office.RecordAsync(office.AsLakshmi, DelegatedActions.SendInterests)));
        Assert.NotNull((await office.GiveAsync(DelegatedActions.SendInterests)).Permission);
    }

    [Fact]
    public async Task A_new_matchmaker_cannot_record_what_the_member_withdrew_before()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        await office.Service.WithdrawPermissionAsync(office.Self, CancellationToken.None);
        await office.ChooseAsync(office.Kiran);
        Assert.Equal("matchmaker.permission_withdrawn", await MatchmakerOffice.RefusalAsync(() => office.RecordAsync(office.AsKiran, DelegatedActions.SendInterests)));
    }

    [Fact]
    public async Task After_the_bureau_withdrew_it_can_be_recorded_again()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.RecordAsync(office.AsLakshmi, DelegatedActions.SendInterests);
        await office.Desk.WithdrawPermissionAsync(office.AsSupervisor, CancellationToken.None);
        Assert.NotNull((await office.RecordAsync(office.AsLakshmi, DelegatedActions.SendInterests)).Permission);
    }

    [Fact]
    public async Task Others_cannot_record_permission()
    {
        await office.ChooseAsync(office.Lakshmi);
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => office.RecordAsync(office.AsKiran, DelegatedActions.SendInterests)));
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => office.RecordAsync(office.AsSupervisor, DelegatedActions.SendInterests)));
    }

    [Theory]
    [InlineData("profile.edit", 30, "matchmaker.action_unknown")]
    [InlineData("interest.send", 31, "matchmaker.days_unknown")]
    public async Task Unknown_choices_are_refused(string action, int days, string code)
    {
        await office.ChooseAsync(office.Lakshmi);
        Assert.Equal(code, await MatchmakerOffice.RefusalAsync(() => office.Service.GrantPermissionAsync(office.Self, new GrantPermissionRequest([action], days), CancellationToken.None)));
    }

    [Theory]
    [InlineData("Online", "Agreed on the phone", "matchmaker.method_unknown")]
    [InlineData("Phone", "  ", "matchmaker.note_required")]
    public async Task Recording_needs_a_method_and_a_note(string method, string note, string code)
    {
        await office.ChooseAsync(office.Lakshmi);
        Assert.Equal(code, await MatchmakerOffice.RefusalAsync(() => office.Desk.RecordPermissionAsync(office.AsLakshmi, new RecordPermissionRequest([DelegatedActions.SendInterests], 90, method, note), CancellationToken.None)));
    }

    [Fact]
    public async Task Permission_needs_a_matchmaker() =>
        Assert.Equal("matchmaker.not_found", await MatchmakerOffice.RefusalAsync(() => office.GiveAsync(DelegatedActions.SendInterests)));
}
