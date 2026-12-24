using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Queries;

public sealed record ProfileSearchCriteria(
    IReadOnlyList<MemberProfileStatus> Statuses,
    Guid? ExcludedOwnerUserId,
    Gender? Gender,
    DateOnly? BornOnOrAfter,
    DateOnly? BornOnOrBefore,
    int? MinHeightCm,
    int? MaxHeightCm,
    IReadOnlyList<string> Religions,
    IReadOnlyList<string> MotherTongues,
    IReadOnlyList<string> Cities,
    IReadOnlyList<string> Educations,
    IReadOnlyList<MaritalStatus> MaritalStatuses,
    int Limit,
    string? Text,
    IReadOnlyList<Guid> OwnerUserIds);
