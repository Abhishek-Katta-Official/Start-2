using Matrimony.Matching.Domain.Entities;

namespace Matrimony.Matching.BusinessLogicServices.Helpers;

public sealed record MemberExclusions(IReadOnlySet<Guid> DismissedCandidateIds, IReadOnlyList<MatchOverride> Overrides, IReadOnlySet<Guid>? WithheldCandidateIds = null, bool IsMemberRestricted = false)
{
    public bool IsBlocked(Guid candidateUserId) =>
        IsMemberRestricted
        || DismissedCandidateIds.Contains(candidateUserId)
        || WithheldCandidateIds?.Contains(candidateUserId) == true
        || Overrides.Any(matchOverride => matchOverride.CandidateUserId == candidateUserId && !matchOverride.IsInclusion);

    public MatchOverride? FindPick(Guid candidateUserId) =>
        Overrides.FirstOrDefault(matchOverride => matchOverride.CandidateUserId == candidateUserId && matchOverride.IsInclusion);
}
