using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;

namespace Matrimony.Matchmaker.BusinessLogicServices.Helpers;

public static class MatchmakerAssignmentRepositoryExtensions
{
    public static async Task<MatchmakerAssignment> RequireActiveAsync(this IMatchmakerAssignmentRepository assignments, Guid memberUserId, CancellationToken cancellationToken) =>
        await assignments.FindActiveAsync(memberUserId, cancellationToken) ?? throw MatchmakerErrors.NotFound();

    public static async Task<MatchmakerAssignment> RequireServedByAsync(this IMatchmakerAssignmentRepository assignments, MatchmakerServiceActor staff, CancellationToken cancellationToken) =>
        await assignments.FindActiveAsync(staff.MemberUserId, cancellationToken) is { } assignment && assignment.MatchmakerUserId == staff.UserId ? assignment : throw MatchmakerErrors.Forbidden();
}
