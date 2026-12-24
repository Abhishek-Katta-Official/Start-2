using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class AssignmentEnder(IMatchmakerDelegationRepository delegations, IMatchmakerProposalRepository proposals, MatchmakerRecorder recorder)
{
    public async Task EndAsync(MatchmakerAssignment assignment, AssignmentEnding ending, CancellationToken cancellationToken)
    {
        assignment.End(ending);
        (await delegations.FindActiveAsync(assignment.MemberUserId, cancellationToken))?.EndWithAssignment(ending);
        foreach (var proposal in await proposals.ListPresentedAsync(assignment.MemberUserId, cancellationToken)) proposal.Close(ending.Now);
        recorder.Record(assignment, MatchmakerActivityActions.AssignmentEnded, ending.ActorUserId);
    }
}
