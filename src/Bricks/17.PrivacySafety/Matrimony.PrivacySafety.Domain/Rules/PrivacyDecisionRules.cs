using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.Domain.Rules;

public static class PrivacyDecisionRules
{
    public const string PolicyVersion = "privacy-policy-2026.12";

    private static readonly IReadOnlySet<RestrictionType> SubjectWithdrawn = new HashSet<RestrictionType> { RestrictionType.ProfileHide, RestrictionType.TemporarySuspension, RestrictionType.PermanentRestriction };

    private static readonly IReadOnlySet<RestrictionType> ActorSuspended = new HashSet<RestrictionType> { RestrictionType.TemporarySuspension, RestrictionType.PermanentRestriction };

    public static readonly IReadOnlyList<RestrictionType> WithholdingRestrictions = [.. SubjectWithdrawn, RestrictionType.AccountReview];

    public static IReadOnlyList<ProfileDiscoverability> HiddenDiscoverabilitiesFor(string action) =>
        Enum.GetValues<ProfileDiscoverability>().Where(discoverability => IsHiddenFrom(action, discoverability)).ToList();

    public static PrivacyRuling Decide(PrivacyDecisionFacts facts) =>
        facts switch
        {
            { IsSelf: true } => PrivacyRuling.Allow("privacy_safety.self"),
            { IsBlocked: true } => PrivacyRuling.Deny(PrivacyDecision.UnavailableReason),
            _ when IsActorRestricted(facts.Action, facts.ActorRestrictions) => PrivacyRuling.Deny("privacy_safety.restricted"),
            _ when facts.SubjectRestrictions.Overlaps(SubjectWithdrawn) => PrivacyRuling.Deny(PrivacyDecision.UnavailableReason),
            _ when facts.SubjectRestrictions.Contains(RestrictionType.AccountReview) => PrivacyRuling.Review("privacy_safety.review_required"),
            _ when IsHiddenFrom(facts.Action, facts.SubjectDiscoverability) => PrivacyRuling.Deny(PrivacyDecision.UnavailableReason),
            _ => PrivacyRuling.Allow("privacy_safety.allowed"),
        };

    public static bool IsActorRestricted(string action, IReadOnlySet<RestrictionType> actorRestrictions) =>
        actorRestrictions.Overlaps(ActorSuspended) || actorRestrictions.Contains(RestrictionFor(action) ?? RestrictionType.PermanentRestriction);

    public static bool IsHiddenFrom(string action, ProfileDiscoverability discoverability) =>
        discoverability == ProfileDiscoverability.Hidden && action is PrivacyActions.Discover or PrivacyActions.ViewProfile
        || discoverability == ProfileDiscoverability.MatchesOnly && action == PrivacyActions.Discover;

    public static bool IsSubjectWithheld(IReadOnlySet<RestrictionType> subjectRestrictions) => subjectRestrictions.Overlaps(SubjectWithdrawn);

    public static RestrictionType? RestrictionFor(string action) =>
        action switch
        {
            PrivacyActions.Discover or PrivacyActions.ViewProfile => RestrictionType.DiscoveryLimit,
            PrivacyActions.SendInterest => RestrictionType.InterestLimit,
            PrivacyActions.SendMessage => RestrictionType.ChatSuspend,
            _ => null,
        };
}
