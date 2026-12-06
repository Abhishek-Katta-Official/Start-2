using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class BlockRecorder(IMemberBlockRepository blocks, IUserDirectory users, PrivacySafetyRecorder recorder, TimeProvider timeProvider)
{
    public async Task<MemberBlock> BlockAsync(Guid userId, BlockMemberRequest request, CancellationToken cancellationToken)
    {
        await EnsureBlockableAsync(userId, request, cancellationToken);
        var existing = await blocks.FindAsync(userId, request.BlockedUserId, cancellationToken);
        var block = existing ?? AddNew(userId, request);
        if (existing is null || existing.Reinstate(ReadReasonCode(request), request.Reason.TrimToNull(), timeProvider.GetUtcNow())) RecordChange(block, userId, PrivacySafetyEventTypes.MemberBlocked);
        return block;
    }

    public bool Revoke(MemberBlock? block, Guid actorUserId)
    {
        if (block is null || !block.Revoke(actorUserId, timeProvider.GetUtcNow())) return false;
        RecordChange(block, actorUserId, PrivacySafetyEventTypes.MemberUnblocked);
        return true;
    }

    private async Task EnsureBlockableAsync(Guid userId, BlockMemberRequest request, CancellationToken cancellationToken)
    {
        MemberBlockRules.EnsureCanBlock(userId, request.BlockedUserId, request.Reason);
        if (!await users.ExistsAsync(request.BlockedUserId, cancellationToken)) throw PrivacySafetyErrors.NotFound();
    }

    private MemberBlock AddNew(Guid userId, BlockMemberRequest request)
    {
        var block = MemberBlock.Create(userId, request.BlockedUserId, ReadReasonCode(request), request.Reason.TrimToNull(), timeProvider.GetUtcNow());
        blocks.Add(block);
        return block;
    }

    private void RecordChange(MemberBlock block, Guid actorUserId, string eventType)
    {
        recorder.Raise(eventType, block.BlockerUserId, block.BlockedUserId, null);
        recorder.Audit(actorUserId, block.BlockerUserId, eventType, nameof(MemberBlock), block.Id);
    }

    private static BlockReasonCode? ReadReasonCode(BlockMemberRequest request) => EnumReader.ReadOptional<BlockReasonCode>(request.ReasonCode, "ReasonCode");
}
