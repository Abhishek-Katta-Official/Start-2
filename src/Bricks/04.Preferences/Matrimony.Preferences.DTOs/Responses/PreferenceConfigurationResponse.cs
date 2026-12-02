namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceConfigurationResponse(string Version, IReadOnlyList<PreferenceSectionResponse> Sections, IReadOnlyList<PreferenceFieldResponse> Fields);
