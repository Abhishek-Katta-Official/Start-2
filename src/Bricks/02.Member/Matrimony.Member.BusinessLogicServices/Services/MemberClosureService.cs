using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberClosureService(
    IMemberDeletionRequestRepository requests,
    MemberAccessGuard guard,
    MemberStaffScopeChecker staffScope,
    MemberClosureWorkflow workflow,
    MemberDetailsReader details,
    MemberChangeCommitter committer,
    MemberClock clock) : IMemberClosureService
{
    public async Task<MemberDeletionRequestResponse> RequestAsync(Guid actorUserId, Guid memberId, CreateDeletionRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.RequestDeletion, cancellationToken);
        var type = EnumReader.Read<DeletionRequestType>(request.RequestType, "Request type");
        var opened = await workflow.OpenAsync(guarded.Member, type, new StatusReason(request.ReasonCode, request.Remarks), clock.For(actorUserId), cancellationToken);
        return await committer.CommitAsync(opened.MapToResponse(), cancellationToken);
    }

    public async Task<IReadOnlyList<MemberDeletionRequestResponse>> ListAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ViewHistory, cancellationToken);
        return (await requests.ListByMemberAsync(guarded.Member.Id, cancellationToken)).MapToResponses();
    }

    public async Task<MemberDeletionRequestResponse> ReviewAsync(Guid actorUserId, Guid memberId, Guid requestId, ReviewDeletionRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.ReviewDeletion, cancellationToken);
        var deletionRequest = await requests.FindAsync(memberId, requestId, cancellationToken) ?? throw MemberErrors.NotFound();
        var reviewed = workflow.Review(guarded.Member, deletionRequest, EnumReader.Read<DeletionReviewDecision>(request.Decision, "Decision"), request.Remarks, clock.For(actorUserId));
        return await committer.CommitAsync(reviewed.MapToResponse(), cancellationToken);
    }

    public async Task<IReadOnlyList<MemberDeletionRequestResponse>> ListOpenAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        var visible = new List<MemberDeletionRequest>();
        foreach (var request in await requests.ListOpenAsync(cancellationToken))
        {
            if (await staffScope.CoversAsync(actorUserId, request.MemberId, cancellationToken)) visible.Add(request);
        }
        return visible.MapToResponses();
    }

    public async Task<MemberDetailsResponse> CloseAsync(Guid actorUserId, Guid memberId, LifecycleRequest request, CancellationToken cancellationToken)
    {
        var guarded = await guard.RequireAsync(actorUserId, memberId, MemberOperation.Close, cancellationToken);
        var context = clock.For(actorUserId);
        var openRequest = (await requests.ListByMemberAsync(memberId, cancellationToken)).FirstOrDefault(item => item.IsOpen)
            ?? await workflow.OpenAsync(guarded.Member, DeletionRequestType.Close, new StatusReason(request.ReasonCode, request.Remarks), context, cancellationToken);
        workflow.Review(guarded.Member, openRequest, DeletionReviewDecision.Approve, request.Remarks, context);
        await committer.CommitAsync(cancellationToken);
        return await details.ReadAsync(guarded, cancellationToken);
    }
}
