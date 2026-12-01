using Matrimony.Matching.Domain.Entities;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public sealed record MemberExclusions(IReadOnlySet<Guid> DismissedCandidateIds, IReadOnlyList<MatchOverride> Overrides)
{
    public bool IsBlocked(Guid candidateUserId) =>
        DismissedCandidateIds.Contains(candidateUserId)
        || Overrides.Any(matchOverride => matchOverride.CandidateUserId == candidateUserId && !matchOverride.IsInclusion);

    public MatchOverride? FindPick(Guid candidateUserId) =>
        Overrides.FirstOrDefault(matchOverride => matchOverride.CandidateUserId == candidateUserId && matchOverride.IsInclusion);
}
