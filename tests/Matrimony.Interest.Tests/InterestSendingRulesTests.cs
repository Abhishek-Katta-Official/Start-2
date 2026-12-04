using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;
using static Matrimony.Interest.Tests.InterestTestData;

namespace Matrimony.Interest.Tests;

public sealed class InterestSendingRulesTests
{
    private static readonly InterestPolicySettings Settings = InterestPolicySettings.Default;

    private static InterestSendHistory History(InterestRequest? latest = null, InterestConnection? connection = null, int pendingOutgoing = 0, int sentToday = 0, bool hasPaidPlan = false) =>
        new(latest, connection, pendingOutgoing, 0, sentToday, hasPaidPlan);

    [Fact]
    public void ASenderCannotSendAgainAfterADecline()
    {
        var declined = Send();
        declined.Decline(By(Receiver), InterestReplyInput.None, 500);
        Assert.Equal("interest.reinterest_not_allowed", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureAllowed(History(declined), Settings, Now.AddDays(365))).Code);
    }

    [Fact]
    public void AWithdrawnInterestCanBeSentAgainOnlyAfterTheCooldown()
    {
        var withdrawn = Send();
        withdrawn.Withdraw(By(Sender));
        Assert.Equal("interest.cooling_off", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureAllowed(History(withdrawn), Settings, Now.AddDays(6))).Code);
        InterestSendingRules.EnsureAllowed(History(withdrawn), Settings, Now.AddDays(7));
    }

    [Fact]
    public void ABlockedRequestIsReportedAsNotAvailable()
    {
        var blocked = Send();
        blocked.BlockIfOpen(InterestChange.System(Now, "Blocked"));
        Assert.Equal("interest.not_available", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureAllowed(History(blocked), Settings, Now.AddDays(100))).Code);
    }

    [Fact]
    public void ConnectedMembersCannotSendAnotherInterest()
    {
        var accepted = Send();
        accepted.Accept(By(Receiver), InterestReplyInput.None, 500);
        Assert.Equal("interest.already_accepted", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureAllowed(History(accepted, InterestConnection.Establish(accepted, Now)), Settings, Now)).Code);
    }

    [Fact]
    public void ThePendingOutgoingLimitIsEnforced()
    {
        Assert.Equal("interest.pending_limit", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureAllowed(History(pendingOutgoing: 20), Settings, Now)).Code);
    }

    [Fact]
    public void AFreeMemberAtTheDailyLimitIsAskedToUpgrade()
    {
        Assert.Equal("interest.upgrade_required", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureAllowed(History(sentToday: 5), Settings, Now)).Code);
    }

    [Fact]
    public void APaidMemberAtTheDailyLimitWaitsForTomorrow()
    {
        Assert.Equal("interest.daily_limit", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureAllowed(History(sentToday: 10, hasPaidPlan: true), Settings, Now)).Code);
    }

    [Fact]
    public void ASubscriptionCanBeRequiredBeforeSending()
    {
        Assert.Equal("interest.upgrade_required", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureAllowed(History(), Settings with { RequireSubscription = true }, Now)).Code);
    }
}
