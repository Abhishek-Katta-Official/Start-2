using Matrimony.Matchmaker.BusinessLogicServices.Helpers;
using Matrimony.Matchmaker.BusinessLogicServices.Mappers;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Matchmaker.BusinessLogicServices.Services;

public sealed class MatchmakerAssigner(IMatchmakerAssignmentRepository assignments, AssignmentValidator validator, AssignmentWriter writer) : IMatchmakerAssigner
{
    public async Task EnsureAssignableAsync(MatchmakerAssignmentCommand command, CancellationToken cancellationToken) =>
        await validator.RequireAsync(command.MapToOrder(), await assignments.ReadActiveAsync(command.MemberUserId, cancellationToken), cancellationToken);

    public Task AssignAsync(MatchmakerAssignmentCommand command, CancellationToken cancellationToken) =>
        writer.AssignAsync(command.MapToOrder(), cancellationToken);

    public Task ReleaseAsync(Guid memberUserId, Guid actorUserId, CancellationToken cancellationToken) =>
        writer.ReleaseAsync(memberUserId, actorUserId, actorUserId == memberUserId ? AssignmentReasons.LeftByMember : AssignmentReasons.LeftByBureau, cancellationToken);
}
