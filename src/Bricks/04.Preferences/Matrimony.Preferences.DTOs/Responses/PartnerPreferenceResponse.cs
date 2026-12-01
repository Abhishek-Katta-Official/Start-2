namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PartnerPreferenceResponse(
    Guid Id,
    Guid OwnerUserId,
    int? MinAge,
    int? MaxAge,
    int? MinHeightCm,
    int? MaxHeightCm,
    IReadOnlyList<string> Religions,
    IReadOnlyList<string> MotherTongues,
    IReadOnlyList<string> Cities,
    IReadOnlyList<string> Educations,
    IReadOnlyList<string> MaritalStatuses,
    IReadOnlyList<string> MustHaves,
    DateTimeOffset? UpdatedOn);
