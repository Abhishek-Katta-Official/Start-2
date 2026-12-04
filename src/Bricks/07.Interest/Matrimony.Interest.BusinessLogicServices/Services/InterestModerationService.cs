using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestModerationService(
    IInterestRequestRepository interests,
    IInterestConnectionRepository connections,
    IInterestAuditRepository audits,
    InterestAccessGuard access,
    InterestLoader loader,
    InterestModerationRecorder recorder,
    InterestStaffScope staff,
    InterestClock clock) : IInterestModerationService
{
    public const int DefaultAuditTake = 100;

    public async Task<IReadOnlyList<InterestCaseResponse>> ListUnderReviewAsync(Guid staffUserId, CancellationToken cancellationToken)
    {
        var visible = new List<InterestCaseResponse>();
        foreach (var interest in await interests.ListUnderReviewAsync(cancellationToken))
        {
            if (await staff.CoversAsync(staffUserId, interest.SenderUserId, cancellationToken) || await staff.CoversAsync(staffUserId, interest.ReceiverUserId, cancellationToken)) visible.Add(interest.MapToCase());
        }
        return visible;
    }

    public async Task<InterestCaseResponse> HoldAsync(Guid staffUserId, Guid interestId, InterestReasonRequest request, CancellationToken cancellationToken)
    {
        var (interest, change) = await BeginAsync(staffUserId, interestId, request.Reason, cancellationToken);
        interest.HoldForReview(change);
        return await recorder.RecordAsync(interest, InterestEventTypes.InterestUnderReview, InterestAuditActions.HeldForReview, change, cancellationToken);
    }

    public async Task<InterestCaseResponse> ReviewAsync(Guid staffUserId, Guid interestId, InterestReviewRequest request, CancellationToken cancellationToken)
    {
        var decision = EnumReader.Read<InterestReviewDecision>(request.Decision, "Decision");
        var (interest, change) = await BeginAsync(staffUserId, interestId, request.Reason, cancellationToken);
        return await recorder.RecordAsync(interest, ApplyDecision(interest, decision, change), InterestAuditActions.Reviewed, change, cancellationToken);
    }

    public async Task<InterestCaseResponse> CancelAsync(Guid staffUserId, Guid interestId, InterestReasonRequest request, CancellationToken cancellationToken)
    {
        var (interest, change) = await BeginAsync(staffUserId, interestId, request.Reason, cancellationToken);
        interest.Cancel(change);
        return await recorder.RecordAsync(interest, InterestEventTypes.InterestCancelled, InterestAuditActions.Cancelled, change, cancellationToken);
    }

    public async Task<IReadOnlyList<InterestAuditResponse>> ListAuditAsync(Guid? interestId, int? take, CancellationToken cancellationToken) =>
        (await audits.ListAsync(interestId, Math.Clamp(take ?? DefaultAuditTake, 1, 500), cancellationToken)).Select(audit => audit.MapToResponse()).ToList();

    public async Task<InterestRequestStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        (await interests.CountByStatusAsync(cancellationToken)).MapToStatistics(await connections.CountOpenAsync(cancellationToken)).MapToResponse();

    private async Task<(InterestRequest Interest, InterestChange Change)> BeginAsync(Guid staffUserId, Guid interestId, string? reason, CancellationToken cancellationToken)
    {
        var interest = await loader.RequireAsync(interestId, cancellationToken);
        await access.EnsureStaffCoversAsync(staffUserId, interest, cancellationToken);
        return (interest, clock.Change(new InterestActor(staffUserId, staffUserId, InterestSource.Admin), InterestRules.EnsureReason(reason)));
    }

    private static string ApplyDecision(InterestRequest interest, InterestReviewDecision decision, InterestChange change) =>
        decision switch
        {
            InterestReviewDecision.Clear => Run(() => interest.ClearReview(change), InterestEventTypes.InterestReviewCleared),
            InterestReviewDecision.Block => Run(() => interest.BlockIfOpen(change), InterestEventTypes.InterestBlocked),
            _ => Run(() => interest.Cancel(change), InterestEventTypes.InterestCancelled),
        };

    private static string Run(Action apply, string eventType)
    {
        apply();
        return eventType;
    }
}
