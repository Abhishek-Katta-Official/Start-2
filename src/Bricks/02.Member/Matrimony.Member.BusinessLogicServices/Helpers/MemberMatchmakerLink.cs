using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Matchmaking;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberMatchmakerLink(IMatchmakerAssigner assigner, IMatchmakerDirectory directory, IPermissionReader permissions, TenantScopeGuard tenantScope, MemberBureauSync bureauSync, MemberChangeCommitter committer, MemberClock clock)
{
    public const string StaffPermission = "MEMBER.BRANCH.ASSIGN";
    public const string AssignmentManagePermission = "MATCHMAKER.ASSIGNMENT.MANAGE";
    public const string AssignmentViewPermission = "MATCHMAKER.ASSIGNMENT.VIEW";

    public async Task EnsureAssignableAsync(Guid actorUserId, MemberAccount member, AssignBureauRequest request, CancellationToken cancellationToken)
    {
        if (actorUserId != member.UserId && await permissions.HasPermissionAsync(actorUserId, StaffPermission, cancellationToken)) await EnsureStaffCanAssignAsync(actorUserId, member, request, cancellationToken);
        await assigner.EnsureAssignableAsync(MapToCommand(actorUserId, member.UserId, request), cancellationToken);
    }

    public async Task AssignOrRestoreAsync(Guid actorUserId, MemberAccount member, BureauPlacement previous, AssignBureauRequest request)
    {
        try
        {
            await assigner.AssignAsync(MapToCommand(actorUserId, member.UserId, request), CancellationToken.None);
        }
        catch
        {
            await RestoreAsync(actorUserId, member, previous);
            throw;
        }
    }

    private async Task RestoreAsync(Guid actorUserId, MemberAccount member, BureauPlacement previous)
    {
        member.RestoreMatchmaker(previous.MatchmakerId);
        if (previous.BranchId is { } branchId && branchId != member.BranchId) await bureauSync.SyncAsync(member, branchId, clock.For(actorUserId), CancellationToken.None);
        await committer.CommitAsync(CancellationToken.None);
    }

    private async Task EnsureStaffCanAssignAsync(Guid actorUserId, MemberAccount member, AssignBureauRequest request, CancellationToken cancellationToken)
    {
        await tenantScope.EnsureBranchAsync(actorUserId, request.BranchId, cancellationToken);
        BranchMoveRules.EnsureFirstPlacement(member.BranchId, request.BranchId);
        var isReplacing = member.MatchmakerId is { } current && current != request.MatchmakerId;
        if (isReplacing && !await permissions.HasPermissionAsync(actorUserId, AssignmentManagePermission, cancellationToken)) throw MemberErrors.Forbidden();
    }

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
