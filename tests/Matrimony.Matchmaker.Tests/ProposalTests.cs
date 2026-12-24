using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;

namespace Matrimony.Matchmaker.Tests;

public sealed class ProposalTests
{
    private readonly MatchmakerOffice office = new();

    [Fact]
    public async Task A_proposal_is_shown_to_the_member_and_never_to_the_candidate()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.ProposeAsync();
        await office.DispatchAsync();
        var proposal = (await office.Service.OpenAsync(office.Self, CancellationToken.None)).Proposals.Single();
        Assert.Equal(("Ravi K.", true, "Presented"), (proposal.DisplayName, proposal.IsAvailable, proposal.Status));
        Assert.All(office.Platform.Notifications, notification => Assert.Equal(office.Member, notification.RecipientUserId));
    }

    [Fact]
    public async Task The_same_match_is_not_proposed_twice_while_open()
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.ProposeAsync();
        Assert.Equal("matchmaker.proposal_open", await MatchmakerOffice.RefusalAsync(() => office.ProposeAsync()));
        office.Time.Now += TimeSpan.FromDays(14);
        Assert.Equal(["Presented", "Expired"], (await office.ProposeAsync()).Proposals.Select(proposal => proposal.Status));
    }

    [Theory]
    [InlineData("Female")]
    [InlineData("female")]
    public async Task Candidates_of_the_same_gender_are_refused(string gender)
    {
        await office.ChooseAsync(office.Lakshmi);
        office.Platform.Publish(office.Candidate, gender, "Rani K.");
        Assert.Equal("matchmaker.candidate_unavailable", await MatchmakerOffice.RefusalAsync(() => office.ProposeAsync()));
    }

    [Fact]
    public async Task Unknown_gender_does_not_block_a_proposal()
    {
        await office.ChooseAsync(office.Lakshmi);
        office.Platform.Publish(office.Candidate, null, "Sam K.");
        Assert.Single((await office.ProposeAsync()).Proposals);
    }

    [Fact]
    public async Task Unpublished_withheld_and_own_profiles_are_refused()
    {
        await office.ChooseAsync(office.Lakshmi);
        office.Platform.Withheld.Add(office.Candidate);
        foreach (var candidate in new[] { office.Candidate, office.Member, office.Lakshmi.UserId, Guid.NewGuid() })
            Assert.Equal("matchmaker.candidate_unavailable", await MatchmakerOffice.RefusalAsync(() => office.ProposeAsync(candidate)));
    }

    [Fact]
    public async Task Nothing_is_proposed_when_privacy_cannot_be_checked()
    {
        await office.ChooseAsync(office.Lakshmi);
        office.Platform.IsPrivacyDown = true;
        Assert.Equal("matchmaker.candidate_unavailable", await MatchmakerOffice.RefusalAsync(() => office.ProposeAsync()));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task A_candidate_who_became_unavailable_is_hidden_everywhere(bool isWithheld, bool isPrivacyDown)
    {
        await office.ChooseAsync(office.Lakshmi);
        await office.ProposeAsync();
        (office.Platform.IsPrivacyDown, _) = (isPrivacyDown, isWithheld && office.Platform.Withheld.Add(office.Candidate));
        var service = await office.Service.OpenAsync(office.Self, CancellationToken.None);
        Assert.Equal((false, "This profile is not available", null, null, string.Empty), (service.Proposals.Single().IsAvailable, service.Proposals.Single().DisplayName, service.Proposals.Single().Age, service.Proposals.Single().City, service.Proposals.Single().Reason));
        Assert.All(service.Activity, activity => Assert.Null(activity.TargetName));
    }

    [Fact]
    public async Task The_member_answers_once_with_a_reason()
    {
        var proposal = await ProposeForMemberAsync();
        var answered = (await AnswerAsync(proposal, new AnswerProposalRequest(false, "location", "Too far"))).Proposals.Single();
        Assert.Equal(("NotInterested", "The location does not suit us", "Too far"), (answered.Status, answered.AnswerReason, answered.AnswerNote));
        Assert.Equal("matchmaker.proposal_closed", await MatchmakerOffice.RefusalAsync(() => AnswerAsync(proposal, new AnswerProposalRequest(true, null, null))));
    }

    [Fact]
    public async Task An_expired_proposal_is_closed()
    {
        var proposal = await ProposeForMemberAsync();
        office.Time.Now += TimeSpan.FromDays(14);
        Assert.Equal("matchmaker.proposal_closed", await MatchmakerOffice.RefusalAsync(() => AnswerAsync(proposal, new AnswerProposalRequest(true, null, null))));
    }

    [Fact]
    public async Task Unknown_reasons_and_missing_answers_are_refused()
    {
        var proposal = await ProposeForMemberAsync();
        Assert.Equal("matchmaker.reason_required", await MatchmakerOffice.RefusalAsync(() => AnswerAsync(proposal, new AnswerProposalRequest(false, "rude", null))));
        Assert.Equal("matchmaker.answer_required", await MatchmakerOffice.RefusalAsync(() => AnswerAsync(proposal, new AnswerProposalRequest(null, null, null))));
    }

    [Fact]
    public async Task The_matchmaker_takes_back_only_open_proposals()
    {
        var proposal = await ProposeForMemberAsync();
        var detail = await office.Desk.WithdrawProposalAsync(office.AsLakshmi, proposal, CancellationToken.None);
        Assert.Equal("Withdrawn", detail.Proposals.Single().Status);
        Assert.Equal("matchmaker.proposal_closed", await MatchmakerOffice.RefusalAsync(() => office.Desk.WithdrawProposalAsync(office.AsLakshmi, proposal, CancellationToken.None)));
    }

    private async Task<Guid> ProposeForMemberAsync()
    {
        await office.ChooseAsync(office.Lakshmi);
        return (await office.ProposeAsync()).Proposals.Single().Id;
    }

    private Task<MatchmakerServiceResponse> AnswerAsync(Guid proposalId, AnswerProposalRequest answer) => office.Service.AnswerProposalAsync(office.Self, proposalId, answer, CancellationToken.None);
}
