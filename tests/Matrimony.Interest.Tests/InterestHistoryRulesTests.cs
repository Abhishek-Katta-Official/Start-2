using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel.Interests;
using Matrimony.SharedKernel.Members;
using static Matrimony.Interest.Tests.InterestTestData;

namespace Matrimony.Interest.Tests;

public sealed class InterestHistoryRulesTests
{
    private static readonly Guid Other = Guid.Parse("00000000-0000-0000-0000-0000000000b1");

    [Theory]
    [InlineData(InterestRequestStatus.Pending, true)]
    [InlineData(InterestRequestStatus.InformationRequested, true)]
    [InlineData(InterestRequestStatus.ResponseReceived, true)]
    [InlineData(InterestRequestStatus.UnderReview, true)]
    [InlineData(InterestRequestStatus.Accepted, true)]
    [InlineData(InterestRequestStatus.Declined, true)]
    [InlineData(InterestRequestStatus.Withdrawn, false)]
    [InlineData(InterestRequestStatus.Expired, false)]
    [InlineData(InterestRequestStatus.Cancelled, false)]
    [InlineData(InterestRequestStatus.Blocked, false)]
    public void OnlyOpenAcceptedAndDeclinedInterestsCountAsContacted(InterestRequestStatus status, bool isContacted)
    {
        Assert.Equal(isContacted, InterestHistoryRules.IsContacted(status));
    }

    [Fact]
    public void AnOpenInterestReadsSentOrReceivedDependingOnTheReader()
    {
        var interest = Between(Sender, Other);
        Assert.Equal([new InterestContact(Other, InterestStandings.Sent)], InterestHistoryRules.Summarize(Sender, [interest]));
        Assert.Equal([new InterestContact(Sender, InterestStandings.Received)], InterestHistoryRules.Summarize(Other, [interest]));
    }

    [Fact]
    public void ACounterpartWithSeveralRequestsShowsOnlyTheNewest()
    {
        var accepted = Between(Other, Sender);
        accepted.Accept(By(Sender), new InterestReplyInput(null, null), 500);
        Assert.Equal([new InterestContact(Other, InterestStandings.Accepted)], InterestHistoryRules.Summarize(Sender, [accepted, Between(Sender, Other)]));
    }

    [Fact]
    public void AnInterestHeldForReviewStaysHiddenFromTheReceiver()
    {
        var held = Between(Sender, Other);
        held.HoldForReview(By(Sender).Because("Safety check"));
        Assert.Empty(InterestHistoryRules.Summarize(Other, [held]));
        Assert.Single(InterestHistoryRules.Summarize(Sender, [held]));
    }

    [Fact]
    public void WithdrawnInterestsAreLeftOut()
    {
        var withdrawn = Between(Sender, Other);
        withdrawn.Withdraw(By(Sender));
        Assert.Empty(InterestHistoryRules.Summarize(Sender, [withdrawn]));
    }

    private static InterestRequest Between(Guid senderUserId, Guid receiverUserId) =>
        InterestRequest.Send(new InterestOpening("INT-000001", receiverUserId, null, MemberPlacement.None, new EffectiveInterestPolicy(InterestPolicySettings.Default, "P1.T0.B0"), null), By(senderUserId));
}
