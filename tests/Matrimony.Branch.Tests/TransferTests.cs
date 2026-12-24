using Matrimony.Branch.BusinessLogicServices.Helpers;
using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Branches;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Branch.Tests;

public sealed class TransferTests
{
    [Fact]
    public async Task The_receiving_branch_accepts_and_the_member_moves()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync();
        Assert.Equal("Completed", (await office.AcceptAsync(asked.Id)).Status);
        var move = Assert.Single(office.Platform.Moves);
        Assert.Equal((office.Member, office.Hyderabad.Id, office.Karimnagar.Id), (move.MemberUserId, move.FromBranchId, move.ToBranchId));
    }

    [Fact]
    public async Task The_member_hears_about_the_request_and_the_move()
    {
        await using var office = new BranchOffice();
        await office.AcceptAsync((await office.AskAsync()).Id);
        await office.DispatchAsync();
        await office.DispatchAsync();
        Assert.Equal([NotificationTemplateCodes.BranchMoveAsked, NotificationTemplateCodes.BranchMoved], office.Platform.Notifications.Select(notification => notification.TypeCode));
        Assert.All(office.Platform.Notifications, notification => Assert.Equal(office.Member, notification.RecipientUserId));
    }

    [Fact]
    public async Task Nobody_accepts_a_move_they_asked_for()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync(office.Owner);
        Assert.DoesNotContain(TransferActions.Accept, asked.AvailableActions);
        Assert.Equal("branch.same_person", await BranchOffice.RefusalAsync(() => office.AcceptAsync(asked.Id, office.Owner)));
    }

    [Fact]
    public async Task The_sending_branch_cannot_accept()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync();
        Assert.Equal([TransferActions.Cancel], asked.AvailableActions);
        Assert.Equal("branch.forbidden", await BranchOffice.RefusalAsync(() => office.AcceptAsync(asked.Id, office.HyderabadAdmin)));
    }

    [Fact]
    public async Task Another_branch_cannot_ask_for_the_member()
    {
        await using var office = new BranchOffice();
        Assert.Equal("branch.forbidden", await BranchOffice.RefusalAsync(() => office.AskAsync(office.KarimnagarAdmin)));
    }

    [Fact]
    public async Task A_member_has_one_open_move()
    {
        await using var office = new BranchOffice();
        await office.AskAsync();
        Assert.Equal("branch.transfer_open", await BranchOffice.RefusalAsync(() => office.AskAsync()));
    }

    [Fact]
    public async Task The_member_can_refuse_while_the_move_is_open()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync();
        Assert.True(Assert.Single(await office.MemberTransfers.ListAsync(office.Member, office.Member, CancellationToken.None)).CanRefuse);
        Assert.Equal("RefusedByMember", Assert.Single(await office.MemberTransfers.RefuseAsync(office.Member, office.Member, asked.Id, CancellationToken.None)).Status);
        Assert.Equal("branch.transfer_closed", await BranchOffice.RefusalAsync(() => office.AcceptAsync(asked.Id)));
        Assert.Empty(office.Platform.Moves);
    }

    [Fact]
    public async Task A_stranger_cannot_refuse_or_see_the_move()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync();
        var stranger = Guid.NewGuid();
        Assert.Equal("branch.forbidden", await BranchOffice.RefusalAsync(() => office.MemberTransfers.ListAsync(stranger, office.Member, CancellationToken.None)));
        Assert.Equal("branch.transfer_not_found", await BranchOffice.RefusalAsync(() => office.MemberTransfers.RefuseAsync(stranger, stranger, asked.Id, CancellationToken.None)));
    }

    [Fact]
    public async Task A_parent_who_handles_messages_can_refuse_for_the_member()
    {
        await using var office = new BranchOffice();
        var (parent, asked) = (Guid.NewGuid(), await office.AskAsync());
        office.Platform.CommunicationAccess.Add((parent, office.Member));
        Assert.Equal("RefusedByMember", Assert.Single(await office.MemberTransfers.RefuseAsync(parent, office.Member, asked.Id, CancellationToken.None)).Status);
    }

    [Fact]
    public async Task A_member_is_not_moved_to_a_paused_branch()
    {
        await using var office = new BranchOffice();
        await office.ChangeAsync(office.Karimnagar, BranchAction.Suspend);
        Assert.Equal("branch.unavailable", await BranchOffice.RefusalAsync(() => office.AskAsync()));
    }

    [Fact]
    public async Task A_refused_move_ends_as_failed_with_the_reason()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync();
        office.Platform.MoveFailure = new BusinessRuleException("member.branch_changed", "The member has changed branch in the meantime.");
        var answered = await office.AcceptAsync(asked.Id);
        Assert.Equal(("Failed", "The member has changed branch in the meantime."), (answered.Status, answered.DecisionNote));
    }

    [Fact]
    public async Task An_interrupted_move_is_finished_later()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync();
        office.Platform.MoveFailure = new InvalidOperationException("The database is away.");
        Assert.Equal("Accepted", (await office.AcceptAsync(asked.Id)).Status);
        office.Platform.MoveFailure = null;
        Assert.Equal(BranchTransferStatus.Completed, await FinishAsync(office));
    }

    [Fact]
    public async Task An_unanswered_move_expires()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync();
        office.Time.Now = office.Time.Now.AddDays(TransferRules.AnswerDays);
        Assert.Equal("branch.transfer_closed", await BranchOffice.RefusalAsync(() => office.AcceptAsync(asked.Id)));
        await office.KeepUpAsync();
        Assert.Equal(BranchTransferStatus.Expired, Assert.Single(office.Store.Transfers).Status);
    }

    [Fact]
    public async Task A_member_who_changed_at_the_same_moment_is_moved_later()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync();
        office.Platform.MoveFailure = new MemberBranchMoveBusyException(new BusinessRuleException("member.concurrent_change", "Reload."));
        Assert.Equal("Accepted", (await office.AcceptAsync(asked.Id)).Status);
        office.Platform.MoveFailure = null;
        Assert.Equal(BranchTransferStatus.Completed, await FinishAsync(office));
    }

    [Fact]
    public async Task A_second_runner_changes_nothing_after_the_move()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync();
        await office.AcceptAsync(asked.Id);
        await office.Get<TransferCompleter>().CompleteAsync(asked.Id, CancellationToken.None);
        Assert.Single(office.Platform.Moves);
    }

    [Fact]
    public async Task A_branch_that_paused_after_the_request_cannot_accept_and_the_request_stays()
    {
        await using var office = new BranchOffice();
        var asked = await office.AskAsync();
        await office.ChangeAsync(office.Karimnagar, BranchAction.Suspend);
        Assert.Equal("branch.unavailable", await BranchOffice.RefusalAsync(() => office.AcceptAsync(asked.Id)));
        Assert.True(Assert.Single(office.Store.Transfers).IsOpen);
    }

    [Fact]
    public async Task A_member_who_changes_branch_ends_the_open_move()
    {
        await using var office = new BranchOffice();
        await office.AskAsync();
        office.Platform.Placements[office.Member] = new MemberPlacement(BranchOffice.Tenant, office.Karimnagar.Id);
        await HearAsync(office, MemberEventTypes.MemberBranchTransferred);
        Assert.Equal((BranchTransferStatus.Cancelled, TransferSettler.MemberMoved), (office.Store.Transfers.Single().Status, office.Store.Transfers.Single().DecisionNote));
    }

    [Theory]
    [InlineData("Closed", BranchTransferStatus.Cancelled)]
    [InlineData("Active", BranchTransferStatus.Requested)]
    public async Task Upkeep_ends_only_the_moves_of_ended_memberships(string status, BranchTransferStatus expected)
    {
        await using var office = new BranchOffice();
        await office.AskAsync();
        office.Platform.Statuses[office.Member] = status;
        Assert.Equal(expected, await FinishAsync(office));
    }

    [Fact]
    public async Task A_deletion_request_ends_the_move_and_erases_the_words()
    {
        await using var office = new BranchOffice();
        await office.AskAsync();
        await HearAsync(office, MemberEventTypes.MemberDeletionRequested);
        var transfer = Assert.Single(office.Store.Transfers);
        Assert.Equal((BranchTransferStatus.Cancelled, string.Empty, (string?)null), (transfer.Status, transfer.Reason, transfer.DecisionNote));
    }

    private static Task HearAsync(BranchOffice office, string eventType) =>
        office.Get<IMemberEventSubscriber>().HandleAsync(new MemberEventEnvelope(Guid.NewGuid(), eventType, Guid.NewGuid(), office.Member, null, "{}", office.Time.Now), CancellationToken.None);

    private static async Task<BranchTransferStatus> FinishAsync(BranchOffice office)
    {
        await office.KeepUpAsync();
        return Assert.Single(office.Store.Transfers).Status;
    }
}
