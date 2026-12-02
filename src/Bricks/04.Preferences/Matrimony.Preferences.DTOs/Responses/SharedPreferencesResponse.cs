namespace Matrimony.Preferences.DTOs.Responses;

public sealed record SharedPreferencesResponse(Guid OwnerUserId, string Name, IReadOnlyList<PreferenceSummaryLineResponse> Lines);
