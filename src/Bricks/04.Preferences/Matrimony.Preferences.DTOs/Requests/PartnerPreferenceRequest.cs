namespace Matrimony.Preferences.DTOs.Requests;

public sealed record PartnerPreferenceRequest(
    int? MinAge,
    int? MaxAge,
    int? MinHeightCm,
    int? MaxHeightCm,
    IReadOnlyList<string>? Religions,
    IReadOnlyList<string>? MotherTongues,
    IReadOnlyList<string>? Cities,
    IReadOnlyList<string>? Educations,
    IReadOnlyList<string>? MaritalStatuses,
    IReadOnlyList<string>? MustHaves = null);
