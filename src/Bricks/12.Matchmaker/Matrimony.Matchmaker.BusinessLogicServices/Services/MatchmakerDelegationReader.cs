using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.SharedKernel.Matchmaking;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerDelegationReader(IMatchmakerStaffRepository staff, IMatchmakerAssignmentRepository assignments, IMatchmakerDelegationRepository delegations, IMemberStatusReader statuses, TimeProvider timeProvider) : IMatchmakerDelegationReader
{
    public async Task<bool> AllowsAsync(Guid staffUserId, Guid memberUserId, string action, CancellationToken cancellationToken) =>
        await assignments.ReadActiveAsync(memberUserId, cancellationToken) is { } assignment
        && assignment.MatchmakerUserId == staffUserId
        && await IsDelegatedAsync(assignment, action, cancellationToken)
        && await IsWorkingAsync(assignment, cancellationToken)
        && !MemberStatusRules.IsStopped(await statuses.FindStatusAsync(memberUserId, cancellationToken));

    private async Task<bool> IsDelegatedAsync(MatchmakerAssignment assignment, string action, CancellationToken cancellationToken) =>
        (await delegations.ListEffectiveAsync([assignment.MemberUserId], timeProvider.GetUtcNow(), cancellationToken))
            .Any(delegation => delegation.AssignmentId == assignment.Id && delegation.Allows(action, timeProvider.GetUtcNow()));

    private async Task<bool> IsWorkingAsync(MatchmakerAssignment assignment, CancellationToken cancellationToken) =>
        (await staff.ListInAnyTenantAsync([assignment.MatchmakerId], cancellationToken)).Any(matchmaker => matchmaker.IsServing && matchmaker.UserId == assignment.MatchmakerUserId);
}
