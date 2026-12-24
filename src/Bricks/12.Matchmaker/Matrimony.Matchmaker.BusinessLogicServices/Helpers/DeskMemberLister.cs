using Matrimony.Matchmaker.BusinessLogicServices.Mappers;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class DeskMemberLister(IMatchmakerStaffRepository staff, IMatchmakerDelegationRepository delegations, IMatchmakerProposalRepository proposals, MatchmakerPeople people, TimeProvider timeProvider)
{
    public async Task<IReadOnlyList<DeskMemberResponse>> MapAsync(IReadOnlyList<MatchmakerAssignment> assignments, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var memberUserIds = assignments.Select(assignment => assignment.MemberUserId).ToList();
        var matchmakers = (await staff.ListInAnyTenantAsync(assignments.Select(assignment => assignment.MatchmakerId).Distinct().ToList(), cancellationToken)).ToDictionary(matchmaker => matchmaker.Id);
        var permissions = (await delegations.ListEffectiveAsync(memberUserIds, timeProvider.GetUtcNow(), cancellationToken)).ToDictionary(delegation => delegation.AssignmentId);
        var openCounts = await proposals.CountOpenAsync(memberUserIds, timeProvider.GetUtcNow(), cancellationToken);
        var names = await people.ListNamesAsync(memberUserIds, cancellationToken);
        return assignments.Select(assignment => assignment.MapToDeskMember(matchmakers, names, permissions.GetValueOrDefault(assignment.Id), openCounts.GetValueOrDefault(assignment.MemberUserId), assignment.MatchmakerUserId != viewerUserId)).ToList();
    }
}
