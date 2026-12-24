using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.Tests;

public sealed class AssignmentTests
{
    private readonly MatchmakerOffice office = new();

    [Fact]
    public async Task Choosing_a_matchmaker_starts_one_assignment_and_raises_one_event()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.ChooseAsync(office.Lakshmi);
        Assert.Single(office.Store.Assignments, assignment => assignment.IsActive && assignment.MatchmakerUserId == office.Lakshmi.UserId);
        Assert.Single(office.Store.Outbox, message => message.EventType == MatchmakerEventTypes.Assigned);
    }

    [Fact]
    public async Task Another_matchmaker_ends_the_earlier_assignment_its_permission_and_open_proposals()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.GiveAsync(DelegatedActions.SendInterests);
        await office.ProposeAsync();
        await office.ChooseAsync(office.Kiran);
        Assert.Equal((MatchmakerAssignmentStatus.Ended, MatchmakerDelegationStatus.Ended, MatchmakerProposalStatus.Withdrawn), (office.Store.Assignments[0].Status, office.Store.Delegations[0].Status, office.Store.Proposals[0].Status));
        Assert.False(await office.CanAsync(office.Lakshmi, DelegatedActions.SendInterests) || await office.CanAsync(office.Kiran, DelegatedActions.SendInterests));
    }

    [Fact]
    public async Task Checking_an_assignment_writes_nothing()
    {
        await office.Assigner.EnsureAssignableAsync(new MatchmakerAssignmentCommand(office.Member, office.Member, MatchmakerOffice.Branch, office.Lakshmi.Id), CancellationToken.None);
        Assert.Equal((0, 0), (office.Store.SaveCount, office.Store.Assignments.Count));
    }

    [Fact]
    public async Task A_matchmaker_of_another_branch_is_refused() =>
        Assert.Equal("matchmaker.wrong_branch", await MatchmakerOffice.RefusalAsync(() => office.Assigner.EnsureAssignableAsync(new MatchmakerAssignmentCommand(office.Member, office.Member, Guid.NewGuid(), office.Lakshmi.Id), CancellationToken.None)));

    [Fact]
    public async Task An_unknown_matchmaker_is_refused() =>
        Assert.Equal("matchmaker.not_found", await MatchmakerOffice.RefusalAsync(() => office.Assigner.AssignAsync(new MatchmakerAssignmentCommand(office.Member, office.Member, MatchmakerOffice.Branch, Guid.NewGuid()), CancellationToken.None)));

    [Fact]
    public async Task An_archived_matchmaker_is_refused()
    {
        office.Lakshmi.Apply(MatchmakerAction.Archive);
        Assert.Equal("matchmaker.not_active", await MatchmakerOffice.RefusalAsync(() => office.ChooseAsync(office.Lakshmi)));
    }

    [Fact]
    public async Task A_suspended_member_cannot_get_a_matchmaker()
    {
        office.Platform.Statuses[office.Member] = "Suspended";
        Assert.Equal("matchmaker.conflict", await MatchmakerOffice.RefusalAsync(() => office.ChooseAsync(office.Lakshmi)));
    }

    [Fact]
    public async Task Matchmakers_cannot_look_after_themselves() =>
        Assert.Equal("matchmaker.conflict", await MatchmakerOffice.RefusalAsync(() => office.ChooseAsync(office.Lakshmi, office.Lakshmi.UserId)));

    [Theory]
    [InlineData(2, 1)]
    [InlineData(3, 0)]
    public async Task A_conflicting_change_is_tried_three_times(int conflicts, int assignments)
    {
        office.Store.ConflictsLeft = conflicts;
        var failure = await Record.ExceptionAsync(() => office.ChooseAsync(office.Lakshmi));
        Assert.Equal((3, assignments), (office.Store.SaveCount, office.Store.Assignments.Count));
        Assert.Equal(assignments == 0, failure is BusinessRuleException { Code: "matchmaker.conflict" });
    }

    [Fact]
    public async Task Releasing_ends_the_assignment_once()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.Assigner.ReleaseAsync(office.Member, office.Member, CancellationToken.None);
        await office.Assigner.ReleaseAsync(office.Member, office.Member, CancellationToken.None);
        Assert.Single(office.Store.Outbox, message => message.EventType == MatchmakerEventTypes.AssignmentEnded);
        Assert.Equal(AssignmentReasons.LeftByMember, office.Store.Assignments.Single().EndReason);
    }

    [Fact]
    public async Task A_supervisor_reassigns_with_a_reason_that_stays_in_the_history()
    {
        await office.ChooseAsync(office.Lakshmi);
        var detail = await office.Desk.AssignAsync(office.AsSupervisor, new AssignMatchmakerRequest(office.Kiran.Id, "Speaks the family's language"), CancellationToken.None);
        Assert.Equal(("Kiran V.", false), (detail.Member.MatchmakerName, detail.IsMine));
        Assert.Equal("Speaks the family's language", detail.PastAssignments.Single().EndReason);
    }

    [Fact]
    public async Task A_matchmaker_cannot_reassign_members()
    {
        await office.ChooseAsync(office.Lakshmi);
        Assert.Equal("matchmaker.forbidden", await MatchmakerOffice.RefusalAsync(() => office.Desk.AssignAsync(office.AsKiran, new AssignMatchmakerRequest(office.Kiran.Id, "Take over"), CancellationToken.None)));
    }

    [Fact]
    public async Task A_supervisor_must_give_a_reason() =>
        Assert.Equal("matchmaker.reason_required", await MatchmakerOffice.RefusalAsync(() => office.Desk.AssignAsync(office.AsSupervisor, new AssignMatchmakerRequest(office.Kiran.Id, " ok "), CancellationToken.None)));
}
