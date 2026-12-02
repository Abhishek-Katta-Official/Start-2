using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberLifecycleService(
    IMemberStatusHistoryRepository history,
    MemberLookup lookup,
    MemberAccessGuard guard,
    MemberLifecycleChanger lifecycle,
    MemberDetailsReader details,
    MemberChangeCommitter committer,
    MemberClock clock) : IMemberLifecycleService
{
    public async Task<MemberDetailsResponse> ApplyAsync(Guid actorUserId, Guid memberId, string action, LifecycleRequest request, CancellationToken cancellationToken)
    {
        var lifecycleAction = EnumReader.Read<LifecycleAction>(action.Replace("-", string.Empty), "Action");
        var member = await lookup.RequireAsync(memberId, cancellationToken);
        var guarded = await guard.EnsureAsync(actorUserId, member, MemberOperationPolicy.ForLifecycle(lifecycleAction, member.Status), cancellationToken);
        lifecycle.Apply(member, lifecycleAction, new StatusReason(request.ReasonCode, request.Remarks), clock.For(actorUserId));
        await committer.CommitAsync(cancellationToken);
        return await details.ReadAsync(guarded, cancellationToken);
    }

    public async Task<IReadOnlyList<MemberStatusHistoryResponse>> ListStatusHistoryAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ViewHistory, cancellationToken);
        return (await history.ListByMemberAsync(guarded.Member.Id, cancellationToken)).MapToResponses();
    }
}
