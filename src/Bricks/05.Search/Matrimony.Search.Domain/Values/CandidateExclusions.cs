namespace Matrimony.Search.Domain.Values;

public sealed record CandidateExclusions(IReadOnlyList<Guid> ExcludedUserIds, IReadOnlyDictionary<Guid, string> InterestStandings, bool IsContactedExcluded)
{
    public static CandidateExclusions None => new([], new Dictionary<Guid, string>(), false);
}
