using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.Tests;

public sealed class MemberDoorTests
{
    private readonly MatchmakerOffice office = new();

    private readonly Guid relative = Guid.NewGuid();

    [Fact]
    public async Task Staff_do_not_get_in_with_their_staff_permissions()
    {
        await office.ChooseAsync(office.Lakshmi);
        Assert.Equal("matchmaker.forbidden", await OpenAsync(office.Supervisor));
        Assert.Equal("matchmaker.forbidden", await OpenAsync(office.Kiran.UserId));
    }

    [Fact]
    public async Task The_assigned_matchmaker_is_refused_even_when_linked_to_the_member()
    {
        await office.ChooseAsync(office.Lakshmi);
        office.Platform.CommunicationAccess.Add((office.Lakshmi.UserId, office.Member));
        Assert.Equal("matchmaker.forbidden", await OpenAsync(office.Lakshmi.UserId));
    }

    [Fact]
    public async Task Another_matchmaker_is_refused_even_with_communication_access()
    {
        await office.ChooseAsync(office.Lakshmi);
        office.Platform.CommunicationAccess.Add((office.Kiran.UserId, office.Member));
        Assert.Equal("matchmaker.forbidden", await OpenAsync(office.Kiran.UserId));
    }

    [Fact]
    public async Task A_proposal_links_to_the_profile_only_while_it_is_available()
    {
        await office.ChooseAsync(office.Lakshmi);
        var shown = await office.ProposeAsync();
        Assert.Equal(office.Candidate, shown.Proposals.Single().ProfileId);
        office.Platform.Published.Remove(office.Candidate);
        Assert.Null((await office.Service.OpenAsync(office.Self, CancellationToken.None)).Proposals.Single().ProfileId);
    }

    [Fact]
    public async Task A_relative_with_communication_access_can_give_and_withdraw_permission()
    {
        await office.ChooseAsync(office.Lakshmi);
        office.Platform.CommunicationAccess.Add((relative, office.Member));
        var given = await office.Service.GrantPermissionAsync(new(relative, office.Member), new GrantPermissionRequest([DelegatedActions.SendInterests], 180), CancellationToken.None);
        await office.Service.WithdrawPermissionAsync(new(relative, office.Member), CancellationToken.None);
        Assert.Equal(("Online", relative.ToString("N")), (given.Permission!.Method, given.Permission.RecordedByName));
        Assert.Equal("matchmaker.permission_withdrawn", await MatchmakerOffice.RefusalAsync(() => office.RecordAsync(office.AsLakshmi, DelegatedActions.SendInterests)));
    }

    [Fact]
    public async Task Asking_for_a_change_reaches_the_supervisor()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.Service.AskForChangeAsync(office.Self, new AskForChangeRequest("We need someone who speaks Marathi"), CancellationToken.None);
        var listed = await office.Desk.ListAsync(office.Supervisor, "all", CancellationToken.None);
        Assert.Equal("We need someone who speaks Marathi", listed.Single().ChangeRequestReason);
        Assert.Equal(1, (await office.Workload.ListAsync(office.Supervisor, CancellationToken.None)).Single(item => item.MatchmakerId == office.Lakshmi.Id).ChangeRequestCount);
    }

    [Fact]
    public async Task The_matchmaker_does_not_read_why_the_member_wants_someone_else()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.Service.AskForChangeAsync(office.Self, new AskForChangeRequest("He pressures our family"), CancellationToken.None);
        Assert.Null((await office.Desk.ListAsync(office.Lakshmi.UserId, "mine", CancellationToken.None)).Single().ChangeRequestReason);
        Assert.Null((await office.Desk.OpenAsync(office.AsLakshmi, CancellationToken.None)).Member.ChangeRequestReason);
    }

    private Task<string> OpenAsync(Guid actorUserId) => MatchmakerOffice.RefusalAsync(() => office.Service.OpenAsync(new(actorUserId, office.Member), CancellationToken.None));
}
