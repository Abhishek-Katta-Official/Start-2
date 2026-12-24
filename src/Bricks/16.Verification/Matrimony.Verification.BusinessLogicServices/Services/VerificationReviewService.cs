using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Directory;
using Matrimony.Verification.BusinessLogicServices.Helpers;
using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Matrimony.Verification.BusinessLogicServices.Mappers;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.DTOs.Requests;
using Matrimony.Verification.DTOs.Responses;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationReviewService(IVerificationCaseRepository cases, IVerificationAuditRepository audit, IStaffScopeReader scopes, IUserDisplayNameReader names, VerificationCaseLoader loader, EvidenceWriter evidence, EvidenceVault vault, VerificationDecisionMaker decisions, VerificationRecorder recorder, VerificationCommitter committer) : IVerificationReviewService
{
    public const int QueueSize = 200;

    public async Task<IReadOnlyList<VerificationQueueItemResponse>> ListQueueAsync(Guid staffUserId, CancellationToken cancellationToken)
    {
        var scope = VerificationScopeFilter.From(await scopes.ReadAsync(staffUserId, cancellationToken));
        var queue = await cases.ListInScopeAsync(scope, VerificationLifecycle.QueueStatuses, QueueSize, cancellationToken);
        var people = await names.ListDisplayNamesAsync(queue.SelectMany(item => new[] { item.MemberUserId, item.AssignedReviewerUserId ?? item.MemberUserId }).Distinct().ToList(), cancellationToken);
        return queue.Select(item => item.MapToQueueItem(people)).ToList();
    }

    public async Task<VerificationReviewCaseResponse> OpenAsync(Guid staffUserId, Guid caseId, CancellationToken cancellationToken) =>
        await RespondAsync(await loader.RequireForStaffAsync(staffUserId, caseId, cancellationToken), staffUserId, cancellationToken);

    public async Task<VerificationReviewCaseResponse> ClaimAsync(Guid staffUserId, Guid caseId, CancellationToken cancellationToken)
    {
        var item = await loader.RequireForStaffAsync(staffUserId, caseId, cancellationToken);
        ReviewerRules.EnsureIndependent(item, await loader.ListEvidenceAsync(item, cancellationToken), staffUserId);
        ReviewerRules.EnsureClaimable(item, staffUserId, recorder.Now);
        item.Claim(staffUserId, recorder.Now);
        recorder.Audit(item, staffUserId, VerificationAuditActions.Claimed);
        return await CommitAsync(item, staffUserId, cancellationToken);
    }

    public async Task<VerificationEvidenceContent> OpenEvidenceAsync(Guid staffUserId, Guid caseId, Guid evidenceId, CancellationToken cancellationToken)
    {
        var item = await loader.RequireForStaffAsync(staffUserId, caseId, cancellationToken);
        ReviewerRules.EnsureAssigned(item, staffUserId);
        var file = await evidence.RequireAsync(item, evidenceId, cancellationToken);
        recorder.Audit(item, staffUserId, VerificationAuditActions.EvidenceOpened, file.Id);
        await committer.CommitAsync(cancellationToken);
        return new VerificationEvidenceContent(await vault.OpenAsync(file, cancellationToken), file.ContentType);
    }

    public async Task<VerificationReviewCaseResponse> DecideAsync(Guid staffUserId, Guid caseId, DecideVerificationRequest request, CancellationToken cancellationToken)
    {
        var item = await loader.RequireForStaffAsync(staffUserId, caseId, cancellationToken);
        var outcome = VerificationDecisionMaker.Read(staffUserId, EnumReader.Read<VerificationDecision>(request.Decision, "Decision"), request.ReasonCode, request.Notes, recorder.Now);
        await decisions.DecideAsync(await loader.ReadFileAsync(item, staffUserId, cancellationToken), outcome, cancellationToken);
        return await CommitAsync(item, staffUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<VerificationAuditEntryResponse>> ListAuditAsync(Guid staffUserId, Guid caseId, CancellationToken cancellationToken)
    {
        var entries = await audit.ListByCaseAsync((await loader.RequireForStaffAsync(staffUserId, caseId, cancellationToken)).Id, cancellationToken);
        var people = await names.ListDisplayNamesAsync(entries.Select(entry => entry.ActorUserId).OfType<Guid>().Distinct().ToList(), cancellationToken);
        return entries.Select(entry => entry.MapToResponse(people)).ToList();
    }

    private async Task<VerificationReviewCaseResponse> CommitAsync(VerificationCase item, Guid staffUserId, CancellationToken cancellationToken)
    {
        await committer.CommitAsync(cancellationToken);
        return await RespondAsync(item, staffUserId, cancellationToken);
    }

    private async Task<VerificationReviewCaseResponse> RespondAsync(VerificationCase item, Guid staffUserId, CancellationToken cancellationToken)
    {
        var file = await loader.ReadFileAsync(item, staffUserId, cancellationToken);
        var people = file.Reviews.Select(review => review.ReviewerUserId).Append(item.MemberUserId).Append(item.AssignedReviewerUserId ?? staffUserId).Distinct().ToList();
        return file.MapToReviewCase(staffUserId, await names.ListDisplayNamesAsync(people, cancellationToken));
    }
}
