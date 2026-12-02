using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberMergeService
{
    Task<MergePreviewResponse> PreviewAsync(Guid actorUserId, Guid sourceMemberId, Guid targetMemberId, CancellationToken cancellationToken);

    Task<MemberMergeHistoryResponse> MergeAsync(Guid actorUserId, Guid sourceMemberId, MergeMemberRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberMergeHistoryResponse>> ListMergesAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken);
}
