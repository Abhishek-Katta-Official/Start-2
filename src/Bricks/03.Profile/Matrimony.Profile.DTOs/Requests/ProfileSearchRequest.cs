namespace Matrimony.Profile.DTOs.Requests;

public sealed record ProfileSearchRequest(
    string? Gender,
    int? MinAge,
    int? MaxAge,
    int? MinHeightCm,
    int? MaxHeightCm,
    IReadOnlyList<string>? Religions,
    IReadOnlyList<string>? MotherTongues,
    IReadOnlyList<string>? Cities,
    IReadOnlyList<string>? Educations,
    IReadOnlyList<string>? MaritalStatuses,
    IReadOnlyList<string>? RankReligions,
    IReadOnlyList<string>? RankCities,
    IReadOnlyList<string>? RankEducations,
    IReadOnlyList<string>? RankMotherTongues,
    int Page = 1,
    int PageSize = 20,
    string? Text = null,
    IReadOnlyList<Guid>? OwnerUserIds = null,
    bool IsPublishedOnly = false);
