using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class MemberBlockService(IMemberBlockRepository repository, TimeProvider timeProvider) : IMemberBlockService
{
    public async Task<MemberBlockResponse> BlockAsync(Guid userId, BlockMemberRequest request, CancellationToken cancellationToken)
    {
        MemberBlockRules.EnsureCanBlock(userId, request.BlockedUserId, request.Reason);
        var block = await repository.FindAsync(userId, request.BlockedUserId, cancellationToken) ?? MemberBlock.Create(userId, request.BlockedUserId, request.Reason.TrimToNull(), timeProvider.GetUtcNow());
        if (block.CreatedOn == default) repository.Add(block);
        await repository.SaveChangesAsync(cancellationToken);
        return block.MapToResponse();
    }

    public async Task<bool> UnblockAsync(Guid userId, Guid blockedUserId, CancellationToken cancellationToken)
    {
        var block = await repository.FindAsync(userId, blockedUserId, cancellationToken);
        if (block is null) return false;
        repository.Remove(block);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<MemberBlockResponse>> ListAsync(Guid userId, CancellationToken cancellationToken) =>
        (await repository.ListByBlockerAsync(userId, cancellationToken)).Select(block => block.MapToResponse()).ToList();
}
