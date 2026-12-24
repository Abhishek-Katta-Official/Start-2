using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Repositories;

public sealed class MatchmakerMemberEraser(MatchmakerDbContext context) : IMatchmakerMemberEraser
{
    public async Task EraseAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        await context.MatchmakerProposals.IgnoreQueryFilters().Where(proposal => proposal.MemberUserId == memberUserId || proposal.CandidateUserId == memberUserId).ExecuteDeleteAsync(cancellationToken);
        await context.MatchmakerDelegations.Where(delegation => delegation.MemberUserId == memberUserId && delegation.Note != null).ExecuteUpdateAsync(set => set.SetProperty(delegation => delegation.Note, (string?)null), cancellationToken);
        await context.MatchmakerActivities.Where(activity => activity.MemberUserId == memberUserId || activity.TargetUserId == memberUserId).ExecuteUpdateAsync(set => set.SetProperty(activity => activity.TargetUserId, (Guid?)null), cancellationToken);
        await EraseReasonsAsync(memberUserId, cancellationToken);
    }

    private Task EraseReasonsAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        context.MatchmakerAssignments
            .Where(assignment => assignment.MemberUserId == memberUserId)
            .ExecuteUpdateAsync(set => set
                .SetProperty(assignment => assignment.Reason, AssignmentReasons.Removed)
                .SetProperty(assignment => assignment.EndReason, assignment => assignment.EndedOn == null ? null : AssignmentReasons.Removed)
                .SetProperty(assignment => assignment.ChangeRequestReason, (string?)null), cancellationToken);
}
