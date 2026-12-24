using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public sealed class AssignmentValidator(IMatchmakerStaffRepository staff, IMatchmakerAssignmentRepository assignments, IMemberStatusReader statuses)
{
    public async Task<MatchmakerStaff> RequireAsync(AssignmentOrder order, MatchmakerAssignment? current, CancellationToken cancellationToken)
    {
        var matchmaker = await staff.FindInAnyTenantAsync(order.MatchmakerId, cancellationToken) ?? throw MatchmakerErrors.NotFound();
        AssignmentRules.EnsureBranch(matchmaker, order.BranchId);
        if (current?.MatchmakerId != matchmaker.Id) await EnsureCanTakeAsync(matchmaker, order.MemberUserId, cancellationToken);
        return matchmaker;
    }

    private async Task EnsureCanTakeAsync(MatchmakerStaff matchmaker, Guid memberUserId, CancellationToken cancellationToken)
    {
        AssignmentRules.EnsureActive(matchmaker);
        AssignmentRules.EnsureOtherPerson(matchmaker, memberUserId);
        AssignmentRules.EnsureServed(await statuses.FindStatusAsync(memberUserId, cancellationToken));
        matchmaker.EnsureRoom(await assignments.CountActiveAsync(matchmaker.Id, cancellationToken));
    }
}
