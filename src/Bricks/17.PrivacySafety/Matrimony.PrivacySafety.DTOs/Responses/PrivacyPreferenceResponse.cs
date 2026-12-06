namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record PrivacyPreferenceResponse(string ProfileDiscoverability, string PhotoVisibility, string ContactVisibility, string OnlineStatusVisibility, string LastSeenVisibility, int Version, DateTimeOffset UpdatedAt);
