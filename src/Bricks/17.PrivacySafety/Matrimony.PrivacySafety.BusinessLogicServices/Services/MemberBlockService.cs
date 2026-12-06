using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class MemberBlockService(IMemberBlockRepository blocks, BlockRecorder blockRecorder, PrivacySafetyRecorder recorder, PrivacySafetyCommitter committer) : IMemberBlockService
{
    public async Task<MemberBlockResponse> BlockAsync(Guid userId, BlockMemberRequest request, CancellationToken cancellationToken)
    {
        var block = await blockRecorder.BlockAsync(userId, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return block.MapToResponse();
    }

    public async Task<bool> UnblockAsync(Guid userId, Guid blockedUserId, CancellationToken cancellationToken)
    {
        var isRevoked = blockRecorder.Revoke(await blocks.FindAsync(userId, blockedUserId, cancellationToken), userId);
        if (isRevoked) await committer.CommitAsync(cancellationToken);
        return isRevoked;
    }

    public async Task<IReadOnlyList<MemberBlockResponse>> ListAsync(Guid userId, CancellationToken cancellationToken) =>
        (await blocks.ListActiveByBlockerAsync(userId, cancellationToken)).Select(block => block.MapToResponse()).ToList();

    public async Task<bool> RevokeAsStaffAsync(Guid actorUserId, RevokeBlockRequest request, CancellationToken cancellationToken)
    {
        var reasonCode = TextLimits.Require(request.ReasonCode, TextLimits.ReasonCodeLength, "ReasonCode");
        var isRevoked = blockRecorder.Revoke(await blocks.FindAsync(request.BlockerUserId, request.BlockedUserId, cancellationToken), actorUserId);
        if (isRevoked) await AuditAndCommitAsync(actorUserId, request.BlockerUserId, reasonCode, cancellationToken);
        return isRevoked;
    }

    private async Task AuditAndCommitAsync(Guid actorUserId, Guid blockerUserId, string reasonCode, CancellationToken cancellationToken)
    {
        recorder.Audit(actorUserId, blockerUserId, "block.revoke.staff", nameof(MemberBlock), null, $"Reason: {reasonCode}");
        await committer.CommitAsync(cancellationToken);
    }
}
