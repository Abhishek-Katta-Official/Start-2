using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberMergeService(
    IMemberRecordRepository records,
    MemberLookup lookup,
    MemberAccessGuard guard,
    MemberMergePreviewer previewer,
    MemberMergeExecutor executor,
    MemberChangeCommitter committer,
    MemberClock clock) : IMemberMergeService
{
    public async Task<MergePreviewResponse> PreviewAsync(Guid actorUserId, Guid sourceMemberId, Guid targetMemberId, CancellationToken cancellationToken)
    {
        var source = await guard.RequireAsync(actorUserId, sourceMemberId, MemberOperation.Merge, cancellationToken);
        var target = await guard.RequireAsync(actorUserId, targetMemberId, MemberOperation.Merge, cancellationToken);
        return await previewer.PreviewAsync(source.Member, target.Member, cancellationToken);
    }

    public async Task<MemberMergeHistoryResponse> MergeAsync(Guid actorUserId, Guid sourceMemberId, MergeMemberRequest request, CancellationToken cancellationToken)
    {
        if (!request.Confirm) throw new BusinessRuleException("member.merge_unconfirmed", "Confirm the merge after reviewing the preview.");
        var source = await guard.RequireAsync(actorUserId, sourceMemberId, MemberOperation.Merge, cancellationToken);
        var target = await guard.RequireAsync(actorUserId, request.TargetMemberId, MemberOperation.Merge, cancellationToken);
        var merge = await executor.MergeAsync(source.Member, target.Member, request.Reason, clock.For(actorUserId), cancellationToken);
        return await committer.CommitAsync(merge.MapToResponse(), cancellationToken);
    }

    public async Task<IReadOnlyList<MemberMergeHistoryResponse>> ListMergesAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var member = await lookup.RequireAsync(memberId, cancellationToken);
        await guard.EnsureAsync(actorUserId, member, MemberOperation.ViewHistory, cancellationToken);
        return (await records.ListMergesAsync(memberId, cancellationToken)).MapToResponses();
    }
}
