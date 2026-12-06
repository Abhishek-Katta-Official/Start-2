using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Values;

public sealed record PrivacyDecisionFacts(
    string Action,
    bool IsSelf,
    bool IsBlocked,
    ProfileDiscoverability SubjectDiscoverability,
    IReadOnlySet<RestrictionType> SubjectRestrictions,
    IReadOnlySet<RestrictionType> ActorRestrictions);
