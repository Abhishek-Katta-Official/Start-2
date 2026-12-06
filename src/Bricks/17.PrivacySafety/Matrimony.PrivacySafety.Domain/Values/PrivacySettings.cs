using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Values;

public sealed record PrivacySettings(
    ProfileDiscoverability ProfileDiscoverability,
    AudienceVisibility PhotoVisibility,
    AudienceVisibility ContactVisibility,
    AudienceVisibility OnlineStatusVisibility,
    AudienceVisibility LastSeenVisibility);
