using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberClosureWorkflow(IMemberDeletionRequestRepository requests, MemberLifecycleChanger lifecycle)
{
    public async Task<MemberDeletionRequest> OpenAsync(MemberAccount member, DeletionRequestType type, StatusReason reason, ChangeContext context, CancellationToken cancellationToken)
    {
        if ((await requests.ListByMemberAsync(member.Id, cancellationToken)).Any(request => request.IsOpen)) throw RecordErrors.OpenRequestExists();
        var statusBefore = member.Status;
        lifecycle.Apply(member, DeletionRequestRules.LifecycleActionFor(type), reason, context);
        return requests.Add(MemberDeletionRequest.Open(member.Id, type, reason, statusBefore, context));
    }

    public MemberDeletionRequest Review(MemberAccount member, MemberDeletionRequest request, DeletionReviewDecision decision, string? remarks, ChangeContext context)
    {
        var status = request.Decide(decision, remarks, context);
        if (status == DeletionRequestStatus.Approved) CloseMember(member, request, remarks, context);
        if (status is DeletionRequestStatus.Rejected or DeletionRequestStatus.Cancelled) lifecycle.Apply(member, LifecycleAction.RestoreActive, new StatusReason($"{status}_REQUEST".ToUpperInvariant(), remarks), context);
        return request;
    }

    private void CloseMember(MemberAccount member, MemberDeletionRequest request, string? remarks, ChangeContext context)
    {
        lifecycle.Apply(member, LifecycleAction.Close, new StatusReason(request.ReasonCode, remarks ?? request.Remarks), context);
        if (request.RequestType == DeletionRequestType.Close) request.Decide(DeletionReviewDecision.Complete, remarks, context);
    }
}
