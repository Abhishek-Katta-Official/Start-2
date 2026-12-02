namespace Matrimony.Preferences.DTOs.Requests;

public sealed record ReplacePreferenceFieldOverridesRequest(IReadOnlyList<PreferenceFieldOverrideRequest>? Fields, string? Summary);
