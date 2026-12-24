using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberMatchmakerLink(IMatchmakerAssigner assigner, IMatchmakerDirectory directory, IPermissionReader permissions)
{
    public const string AssignmentViewPermission = "MATCHMAKER.ASSIGNMENT.VIEW";

    public Task EnsureAssignableAsync(Guid actorUserId, Guid memberUserId, AssignBureauRequest request, CancellationToken cancellationToken) =>
        assigner.EnsureAssignableAsync(MapToCommand(actorUserId, memberUserId, request), cancellationToken);

    public Task AssignAsync(Guid actorUserId, Guid memberUserId, AssignBureauRequest request, CancellationToken cancellationToken) =>
        assigner.AssignAsync(MapToCommand(actorUserId, memberUserId, request), cancellationToken);

    public Task ReleaseWhenLeftAsync(MemberAccount member, CancellationToken cancellationToken) =>
        member.MatchmakerId is null ? assigner.ReleaseAsync(member.UserId, member.UserId, cancellationToken) : Task.CompletedTask;

    public async Task EnsureCanListAsync(Guid actorUserId, Guid matchmakerId, CancellationToken cancellationToken)
    {
        var isAllowed = await directory.FindUserIdAsync(matchmakerId, cancellationToken) == actorUserId || await permissions.HasPermissionAsync(actorUserId, AssignmentViewPermission, cancellationToken);
        if (!isAllowed) throw MemberErrors.Forbidden();
    }

    private static MatchmakerAssignmentCommand MapToCommand(Guid actorUserId, Guid memberUserId, AssignBureauRequest request) =>
        new(actorUserId, memberUserId, request.BranchId, request.MatchmakerId);
}
