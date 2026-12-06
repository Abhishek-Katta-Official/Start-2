using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.SharedKernel;
using static Matrimony.PrivacySafety.Tests.PrivacySafetyTestData;

namespace Matrimony.PrivacySafety.Tests;

public sealed class SafetyRestrictionTests
{
    [Fact]
    public void A_low_impact_restriction_starts_at_once_with_its_end_date()
    {
        var restriction = Restriction(RestrictionType.ChatSuspend, durationDays: 7);

        Assert.Equal((RestrictionStatus.Active, Now.AddDays(7)), (restriction.Status, restriction.EndsOn));
        Assert.True(restriction.IsInForceOn(Now.AddDays(6)));
    }

    [Fact]
    public void A_suspension_waits_for_a_second_moderator()
    {
        var restriction = Restriction(RestrictionType.TemporarySuspension, durationDays: 14);

        Assert.Equal(RestrictionStatus.PendingApproval, restriction.Status);
        Assert.Equal("privacy_safety.second_reviewer_required", Assert.Throws<BusinessRuleException>(() => restriction.Approve(Moderator, Now)).Code);
        restriction.Approve(SecondModerator, Now);
        Assert.Equal(RestrictionStatus.Active, restriction.Status);
    }

    [Fact]
    public void An_appeal_is_decided_by_someone_else_and_overturning_ends_the_restriction()
    {
        var restriction = Restriction(RestrictionType.ChatSuspend, durationDays: 7);

        restriction.SubmitAppeal("I was misunderstood.", Now);
        Assert.Throws<BusinessRuleException>(() => restriction.DecideAppeal(Moderator, true, "Wrong person", Now));
        restriction.DecideAppeal(SecondModerator, true, "Wrong person", Now);
        Assert.Equal((RestrictionStatus.Overturned, AppealStatus.Overturned), (restriction.Status, restriction.AppealStatus));
    }

    [Fact]
    public void Only_one_appeal_is_allowed()
    {
        var restriction = Restriction(RestrictionType.InterestLimit, durationDays: 3);

        restriction.SubmitAppeal("First appeal", Now);
        Assert.Equal("privacy_safety.appeal_not_allowed", Assert.Throws<BusinessRuleException>(() => restriction.SubmitAppeal("Second", Now)).Code);
    }

    [Fact]
    public void A_restriction_expires_only_once_its_end_has_passed()
    {
        var restriction = Restriction(RestrictionType.DiscoveryLimit, durationDays: 2);

        Assert.False(restriction.ExpireIfDue(Now.AddDays(1)));
        Assert.True(restriction.ExpireIfDue(Now.AddDays(2)));
        Assert.Equal(RestrictionStatus.Expired, restriction.Status);
    }
}
