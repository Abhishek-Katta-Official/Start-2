using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;

public interface IMemberBlockService
{
    Task<MemberBlockResponse> BlockAsync(Guid userId, BlockMemberRequest request, CancellationToken cancellationToken);

    Task<bool> UnblockAsync(Guid userId, Guid blockedUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberBlockResponse>> ListAsync(Guid userId, CancellationToken cancellationToken);

    Task<bool> RevokeAsStaffAsync(Guid actorUserId, RevokeBlockRequest request, CancellationToken cancellationToken);
}
