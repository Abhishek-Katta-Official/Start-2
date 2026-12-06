using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.Tests;

public sealed class PrivacyDecisionRulesTests
{
    private static readonly IReadOnlySet<RestrictionType> None = new HashSet<RestrictionType>();

    [Fact]
    public void Acting_on_yourself_is_always_allowed()
    {
        Assert.Equal(PrivacyDecisionOutcome.Allow, Decide(PrivacyActions.ViewProfile, isSelf: true, isBlocked: true).Outcome);
    }

    [Fact]
    public void A_block_in_either_direction_denies_with_the_neutral_reason()
    {
        var ruling = Decide(PrivacyActions.SendMessage, isBlocked: true);

        Assert.Equal((PrivacyDecisionOutcome.Deny, PrivacyDecision.UnavailableReason), (ruling.Outcome, ruling.ReasonCode));
    }

    [Theory]
    [InlineData(RestrictionType.ChatSuspend, PrivacyActions.SendMessage, true)]
    [InlineData(RestrictionType.ChatSuspend, PrivacyActions.SendInterest, false)]
    [InlineData(RestrictionType.InterestLimit, PrivacyActions.SendInterest, true)]
    [InlineData(RestrictionType.TemporarySuspension, PrivacyActions.Discover, true)]
    public void Actor_restrictions_limit_only_the_matching_actions(RestrictionType restriction, string action, bool isRestricted)
    {
        Assert.Equal(isRestricted, PrivacyDecisionRules.IsActorRestricted(action, new HashSet<RestrictionType> { restriction }));
    }

    [Fact]
    public void A_hidden_or_suspended_subject_is_unavailable_and_an_account_review_needs_review()
    {
        Assert.Equal(PrivacyDecisionOutcome.Deny, Decide(PrivacyActions.ViewProfile, subject: new HashSet<RestrictionType> { RestrictionType.ProfileHide }).Outcome);
        Assert.Equal(PrivacyDecisionOutcome.RequiresReview, Decide(PrivacyActions.ViewProfile, subject: new HashSet<RestrictionType> { RestrictionType.AccountReview }).Outcome);
        Assert.Equal(PrivacyDecisionOutcome.Deny, Decide(PrivacyActions.ViewProfile, discoverability: ProfileDiscoverability.Hidden).Outcome);
    }

    [Fact]
    public void Matches_only_profiles_are_hidden_from_discovery_but_can_be_viewed()
    {
        Assert.Equal(PrivacyDecisionOutcome.Deny, Decide(PrivacyActions.Discover, discoverability: ProfileDiscoverability.MatchesOnly).Outcome);
        Assert.Equal(PrivacyDecisionOutcome.Allow, Decide(PrivacyActions.ViewProfile, discoverability: ProfileDiscoverability.MatchesOnly).Outcome);
        Assert.Equal([ProfileDiscoverability.MatchesOnly, ProfileDiscoverability.Hidden], PrivacyDecisionRules.HiddenDiscoverabilitiesFor(PrivacyActions.Discover));
    }

    [Fact]
    public void Withheld_subjects_include_account_review_as_well_as_withdrawn_profiles()
    {
        Assert.Contains(RestrictionType.AccountReview, PrivacyDecisionRules.WithholdingRestrictions);
        Assert.Contains(RestrictionType.PermanentRestriction, PrivacyDecisionRules.WithholdingRestrictions);
        Assert.DoesNotContain(RestrictionType.ChatSuspend, PrivacyDecisionRules.WithholdingRestrictions);
    }

    private static PrivacyRuling Decide(string action, bool isSelf = false, bool isBlocked = false, ProfileDiscoverability discoverability = ProfileDiscoverability.PublicToEligible, IReadOnlySet<RestrictionType>? subject = null) =>
        PrivacyDecisionRules.Decide(new PrivacyDecisionFacts(action, isSelf, isBlocked, discoverability, subject ?? None, None));
}
