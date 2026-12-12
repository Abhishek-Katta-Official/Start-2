namespace Matrimony.PrivacySafety.DTOs.Requests;

public sealed record UpdatePrivacyPreferencesRequest(string ProfileDiscoverability, string PhotoVisibility, string ContactVisibility, string OnlineStatusVisibility, string LastSeenVisibility, int? ExpectedVersion = null);
