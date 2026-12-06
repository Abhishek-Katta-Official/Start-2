using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class RestrictionService(
    ISafetyRestrictionRepository restrictions,
    RestrictionLoader loader,
    ModerationScope scope,
    RestrictionEvents events,
    AppealHandler appeals,
    PrivacySafetyRecorder recorder,
    PrivacySafetyCommitter committer,
    TimeProvider timeProvider) : IRestrictionService
{
    public const int PendingQueueSize = 200;

    public async Task<IReadOnlyList<SafetyRestrictionResponse>> ListForSubjectAsync(Guid subjectUserId, CancellationToken cancellationToken)
    {
        await scope.EnsureSubjectInScopeAsync(subjectUserId, cancellationToken);
        return (await restrictions.ListBySubjectAsync(subjectUserId, cancellationToken)).Select(restriction => restriction.MapToResponse()).ToList();
    }

    public async Task<IReadOnlyList<SafetyRestrictionResponse>> ListPendingApprovalAsync(CancellationToken cancellationToken) =>
        (await restrictions.ListPendingApprovalAsync(PendingQueueSize, cancellationToken)).Select(restriction => restriction.MapToResponse()).ToList();

    public async Task<SafetyRestrictionResponse> ReviewAsync(Guid actorUserId, Guid restrictionId, ReviewRestrictionRequest request, CancellationToken cancellationToken)
    {
        var restriction = await loader.RequireForStaffAsync(restrictionId, cancellationToken);
        ApplyReview(restriction, actorUserId, request.IsApproved);
        events.RaiseAppliedIfInForce(restriction);
        recorder.Audit(actorUserId, restriction.SubjectUserId, request.IsApproved ? "restriction.approve" : "restriction.reject", nameof(SafetyRestriction), restriction.Id);
        await committer.CommitAsync(cancellationToken);
        return restriction.MapToResponse();
    }

    public async Task<SafetyRestrictionResponse> LiftAsync(Guid actorUserId, Guid restrictionId, CancellationToken cancellationToken)
    {
        var restriction = await loader.RequireForStaffAsync(restrictionId, cancellationToken);
        restriction.Lift(timeProvider.GetUtcNow());
        events.RaiseRemoved(restriction);
        recorder.Audit(actorUserId, restriction.SubjectUserId, "restriction.lift", nameof(SafetyRestriction), restriction.Id);
        await committer.CommitAsync(cancellationToken);
        return restriction.MapToResponse();
    }

    public async Task<SafetyRestrictionResponse> DecideAppealAsync(Guid actorUserId, Guid restrictionId, DecideAppealRequest request, CancellationToken cancellationToken)
    {
        var restriction = await loader.RequireForStaffAsync(restrictionId, cancellationToken);
        await appeals.DecideAsync(actorUserId, restriction, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return restriction.MapToResponse();
    }

    public async Task<IReadOnlyList<MyRestrictionResponse>> ListMineAsync(Guid userId, CancellationToken cancellationToken) =>
        (await restrictions.ListBySubjectAsync(userId, cancellationToken))
            .Where(restriction => restriction.Status is not (RestrictionStatus.PendingApproval or RestrictionStatus.Rejected))
            .Select(restriction => restriction.MapToMine())
            .ToList();

    public async Task<MyRestrictionResponse> AppealAsync(Guid userId, Guid restrictionId, SubmitAppealRequest request, CancellationToken cancellationToken)
    {
        var restriction = await loader.RequireOwnAsync(userId, restrictionId, cancellationToken);
        await appeals.SubmitAsync(userId, restriction, request, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return restriction.MapToMine();
    }

    private void ApplyReview(SafetyRestriction restriction, Guid actorUserId, bool isApproved)
    {
        if (isApproved) restriction.Approve(actorUserId, timeProvider.GetUtcNow());
        else restriction.Reject(actorUserId, timeProvider.GetUtcNow());
    }
}
