using Matrimony.Matchmaker.Domain.Entities;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed record MatchmakerMemberRecords(Guid MemberUserId, IReadOnlyList<MatchmakerAssignment> Assignments, MatchmakerDelegation? LatestDelegation, IReadOnlyList<MatchmakerProposal> Proposals, IReadOnlyList<MatchmakerActivity> Activities)
{
    public MatchmakerAssignment? ActiveAssignment => Assignments.FirstOrDefault(assignment => assignment.IsActive);

    public IReadOnlyList<Guid> ListCandidateIds() =>
        Proposals.Select(proposal => proposal.CandidateUserId).Concat(Activities.Select(activity => activity.TargetUserId).OfType<Guid>()).Distinct().ToList();

    public IReadOnlyList<Guid> ListPeopleIds() =>
        Activities.Select(activity => activity.ActorUserId).Append(LatestDelegation?.GrantedByUserId).Append(MemberUserId).OfType<Guid>().Distinct().ToList();
}
