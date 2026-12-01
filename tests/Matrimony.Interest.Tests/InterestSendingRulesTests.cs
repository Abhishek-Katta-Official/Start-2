using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Tests;

public sealed class InterestSendingRulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void OpenInterestFromTheOtherMemberPointsToTheInbox()
    {
        var sender = Guid.NewGuid();
        var open = InterestRequest.Send(Guid.NewGuid(), sender, null, Guid.NewGuid(), Now, 30);
        Assert.Equal("interest.awaiting_your_reply", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureNoOpenInterest(open, sender)).Code);
    }

    [Fact]
    public void CoolingOffBlocksResendingUntilItEnds()
    {
        Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureCoolingOffPassed(Now.AddDays(-10), 30, Now));
        InterestSendingRules.EnsureCoolingOffPassed(Now.AddDays(-31), 30, Now);
    }

    [Fact]
    public void FreeMembersOverTheLimitAreAskedToUpgrade() =>
        Assert.Equal("interest.upgrade_required", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureWithinDailyLimit(5, 5, false)).Code);

    [Fact]
    public void PaidMembersOverTheLimitWaitUntilTomorrow() =>
        Assert.Equal("interest.daily_limit", Assert.Throws<BusinessRuleException>(() => InterestSendingRules.EnsureWithinDailyLimit(10, 10, true)).Code);
}
