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
    DateTimeOffset? UpdatedOn,
    IReadOnlyList<MatchPreferenceExclusion>? Exclusions = null,
    IReadOnlyList<string>? PassWhenUnknown = null,
    int? VersionNumber = null,
    IReadOnlyList<MatchCriterion>? Criteria = null)
{
    public static MatchPreferenceSnapshot Open(Guid userId) =>
        new(userId, null, null, null, null, [], [], [], [], [], [], null);

    public IReadOnlyList<MatchCriterion> ListCriteria() => Criteria ?? [];

    public IReadOnlyList<MatchPreferenceExclusion> ListExclusions() => Exclusions ?? [];

    public bool PassesWhenUnknown(string criterion) => PassWhenUnknown?.Contains(criterion, StringComparer.OrdinalIgnoreCase) == true;
}
