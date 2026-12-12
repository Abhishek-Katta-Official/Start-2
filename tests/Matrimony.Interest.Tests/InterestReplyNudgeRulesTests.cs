using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;
using static Matrimony.Interest.Tests.InterestTestData;

namespace Matrimony.Interest.Tests;

public sealed class InterestReplyNudgeRulesTests
{
    private static readonly InterestPolicySettings Settings = InterestPolicySettings.Default;

    [Fact]
    public void ThePlatformDefaultsAreTenInterestsOverThreeDays()
    {
        Assert.Equal((10, 3), (Settings.ReplyNudgeThreshold, Settings.ReplyNudgeAfterDays));
    }

    [Theory]
    [InlineData(9, false)]
    [InlineData(10, true)]
    [InlineData(11, true)]
    public void SendingPausesAtTheThreshold(int overdueCount, bool isPaused)
    {
        Assert.Equal(isPaused, InterestReplyNudgeRules.IsSendingPaused(overdueCount, Settings));
    }

    [Fact]
    public void AnInterestIsOverdueOnlyAfterTheWaitingDays()
    {
        Assert.Equal((false, false, true), (
            InterestReplyNudgeRules.IsOverdue(Now.AddDays(-2), Settings, Now),
            InterestReplyNudgeRules.IsOverdue(Now.AddDays(-3), Settings, Now),
            InterestReplyNudgeRules.IsOverdue(Now.AddDays(-3).AddMinutes(-1), Settings, Now)));
    }

    [Fact]
    public void OnlyRequestsWaitingForTheReceiverCount()
    {
        Assert.Equal((true, true, false, false), (
            InterestReplyNudgeRules.IsAwaitingReceiver(InterestRequestStatus.Pending),
            InterestReplyNudgeRules.IsAwaitingReceiver(InterestRequestStatus.ResponseReceived),
            InterestReplyNudgeRules.IsAwaitingReceiver(InterestRequestStatus.InformationRequested),
            InterestReplyNudgeRules.IsAwaitingReceiver(InterestRequestStatus.Accepted)));
    }

    [Fact]
    public void AMemberWithTooManyOverdueRepliesIsRefusedWithTheCounts()
    {
        var error = Assert.Throws<BusinessRuleException>(() => InterestReplyNudgeRules.Decide(12, Settings, InterestSource.Self));
        Assert.Equal("interest.reply_pending", error.Code);
        Assert.Contains("overdueCount=12", error.Details);
        Assert.Contains("threshold=10", error.Details);
    }

    [Fact]
    public void FamilyDelegatesDoNotBypassTheNudge()
    {
        Assert.Equal("interest.reply_pending", Assert.Throws<BusinessRuleException>(() => InterestReplyNudgeRules.Decide(10, Settings, InterestSource.Family)).Code);
    }

    [Theory]
    [InlineData(InterestSource.Matchmaker)]
    [InlineData(InterestSource.Admin)]
    public void StaffBypassTheNudgeAndTheBypassIsAudited(InterestSource source)
    {
        var decision = InterestReplyNudgeRules.Decide(12, Settings, source);
        var audit = InterestReplyNudgeRules.DescribeBypass(12, Settings, source);
        Assert.Equal((InterestReplyNudgeDecision.Bypassed, InterestAuditActions.ReplyNudgeBypassed), (decision, audit.Action));
        Assert.Contains("overdueCount=12", audit.Metadata);
    }

    [Fact]
    public void BelowTheThresholdEveryoneMaySend()
    {
        Assert.Equal(InterestReplyNudgeDecision.Allowed, InterestReplyNudgeRules.Decide(9, Settings, InterestSource.Self));
    }

    [Fact]
    public void AThresholdOfZeroTurnsTheNudgeOff()
    {
        Assert.Equal(InterestReplyNudgeDecision.Allowed, InterestReplyNudgeRules.Decide(500, Settings with { ReplyNudgeThreshold = 0 }, InterestSource.Self));
    }

    [Theory]
    [InlineData(10, 5, 5)]
    [InlineData(10, 20, 10)]
    [InlineData(10, 0, 10)]
    [InlineData(0, 7, 7)]
    [InlineData(0, 0, 0)]
    public void NarrowingKeepsTheStricterThreshold(int parent, int child, int expected)
    {
        Assert.Equal(expected, InterestReplyNudgeRules.NarrowThreshold(parent, child));
    }

    [Fact]
    public void NarrowingKeepsTheFewerDays()
    {
        Assert.Equal(2, InterestPolicyRules.Narrow(Settings, Settings with { ReplyNudgeAfterDays = 2 }).ReplyNudgeAfterDays);
        Assert.Equal(3, InterestPolicyRules.Narrow(Settings, Settings with { ReplyNudgeAfterDays = 7 }).ReplyNudgeAfterDays);
    }

    [Theory]
    [InlineData(20, 3)]
    [InlineData(0, 3)]
    [InlineData(10, 5)]
    public void ATenantCannotLoosenTheNudge(int threshold, int afterDays)
    {
        var error = Assert.Throws<BusinessRuleException>(() => InterestPolicyRules.EnsureOnlyTightens(Settings, Settings with { ReplyNudgeThreshold = threshold, ReplyNudgeAfterDays = afterDays }));
        Assert.Equal("interest.policy_too_loose", error.Code);
    }

    [Theory]
    [InlineData(5, 3)]
    [InlineData(10, 1)]
    public void ATenantCanTightenTheNudge(int threshold, int afterDays)
    {
        InterestPolicyRules.EnsureOnlyTightens(Settings, Settings with { ReplyNudgeThreshold = threshold, ReplyNudgeAfterDays = afterDays });
    }

    [Fact]
    public void ATenantCanTurnTheNudgeOnWhenThePlatformHasItOff()
    {
        InterestPolicyRules.EnsureOnlyTightens(Settings with { ReplyNudgeThreshold = 0 }, Settings with { ReplyNudgeThreshold = 15 });
    }

    [Fact]
    public void OutOfRangeNudgeValuesAreReported()
    {
        var error = Assert.Throws<BusinessRuleException>(() => InterestPolicyRules.EnsureValid(Settings with { ReplyNudgeThreshold = -1, ReplyNudgeAfterDays = 0 }));
        Assert.Equal(("interest.invalid_policy", 2), (error.Code, error.Details.Count));
    }

    [Fact]
    public void ThePlatformCeilingAllowsAnyValidNudge()
    {
        var ceiling = InterestPolicyRules.ParentFor(new InterestPolicyLayers(null, null, null), InterestPolicyScope.Platform);
        InterestPolicyRules.EnsureOnlyTightens(ceiling, Settings with { ReplyNudgeThreshold = 0, ReplyNudgeAfterDays = InterestReplyNudgeRules.MaximumAfterDays });
    }
}
