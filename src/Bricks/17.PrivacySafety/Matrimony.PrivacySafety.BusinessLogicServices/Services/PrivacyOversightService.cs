using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.DTOs.Responses;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class PrivacyOversightService(
    IPrivacyAuditRepository audit,
    IModerationCaseRepository cases,
    ISafetyRestrictionRepository restrictions,
    IDataSubjectRequestRepository requests,
    IMemberBlockRepository blocks,
    IPrivacyPolicyDecider decider,
    ModerationScope scope,
    TimeProvider timeProvider) : IPrivacyOversightService
{
    public const int DefaultAuditSize = 100;

    public const int MaximumAuditSize = 500;

    public async Task<IReadOnlyList<PrivacyAuditEntryResponse>> ListAuditAsync(Guid? subjectUserId, int? take, CancellationToken cancellationToken) =>
        (await audit.ListAsync(subjectUserId, Math.Clamp(take ?? DefaultAuditSize, 1, MaximumAuditSize), cancellationToken)).Select(entry => entry.MapToResponse()).ToList();

    public async Task<PrivacySafetyStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        new(
            await cases.CountOpenAsync(scope.TenantId, cancellationToken),
            await restrictions.CountInForceAsync(timeProvider.GetUtcNow(), cancellationToken),
            (await restrictions.ListPendingApprovalAsync(RestrictionService.PendingQueueSize, cancellationToken)).Count,
            (await requests.ListOpenAsync(DataSubjectRequestService.OpenQueueSize, cancellationToken)).Count,
            await blocks.CountActiveAsync(cancellationToken));

    public async Task<PrivacyDecisionResponse> DecideAsync(Guid actorUserId, Guid subjectUserId, string action, CancellationToken cancellationToken) =>
        (await decider.DecideOrDenyAsync(new PrivacyDecisionRequest(actorUserId, subjectUserId, action), cancellationToken)).MapToResponse();
}
