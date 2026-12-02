namespace Matrimony.Preferences.DTOs.Requests;

public sealed record PreferenceSettingsRequest(string? Name, string? Description, string? Visibility, DateTimeOffset? EffectiveFrom, DateTimeOffset? EffectiveTo);
