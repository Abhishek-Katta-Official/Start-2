namespace Matrimony.Search.Domain.Values;

public sealed record CandidateExclusions(IReadOnlyList<Guid> ExcludedUserIds, IReadOnlyList<Guid> ContactedUserIds, bool IsContactedExcluded)
{
    public static CandidateExclusions None => new([], [], false);
}
