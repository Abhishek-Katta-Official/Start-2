namespace Matrimony.SharedKernel.Matching;

public sealed record MatchPreferenceSnapshot(
    Guid UserId,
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
    DateTimeOffset? UpdatedOn)
{
    public static MatchPreferenceSnapshot Open(Guid userId) =>
        new(userId, null, null, null, null, [], [], [], [], [], [], null);
}
