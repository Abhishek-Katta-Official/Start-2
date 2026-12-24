using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.BusinessLogicServices.Helpers;
using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Matrimony.Verification.BusinessLogicServices.Mappers;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.DTOs.Requests;
using Matrimony.Verification.DTOs.Responses;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationCentreService(IVerificationCaseRepository cases, IVerificationEvidenceRepository evidence, IVerificationRecordRepository records, VerificationCaseLoader loader, VerificationRequester requester, EvidenceWriter writer, VerificationCaseCloser closer, VerificationRecorder recorder, VerificationCommitter committer) : IVerificationCentreService
{
    public async Task<VerificationCentreResponse> OpenAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var items = await cases.ListByMemberAsync(memberUserId, cancellationToken);
        var files = (await evidence.ListAsync(items.Select(item => item.Id).ToList(), cancellationToken)).ToLookup(file => file.VerificationCaseId);
        return new VerificationCentreResponse(VerificationTypeCatalogue.Enabled.Select(type => type.MapToResponse(VerificationRequestRules.CanRequest(items.Where(item => item.TypeCode == type.Code), recorder.Now))).ToList(), items.Select(item => item.MapToResponse(files[item.Id].ToList(), recorder.Now)).ToList());
    }

    public async Task<VerificationCaseResponse> RequestAsync(VerificationActor actor, RequestVerificationRequest request, CancellationToken cancellationToken)
    {
        var item = await requester.RequestAsync(actor, request, cancellationToken);
        return await CommitAsync(item, cancellationToken);
    }

    public async Task<VerificationCaseResponse> AddEvidenceAsync(VerificationActor actor, Guid caseId, VerificationUpload upload, CancellationToken cancellationToken)
    {
        var item = await loader.RequireForMemberAsync(actor, caseId, cancellationToken);
        await writer.AddAsync(item, actor, upload, cancellationToken);
        return await RespondAsync(item, cancellationToken);
    }

    public async Task<VerificationCaseResponse> RemoveEvidenceAsync(VerificationActor actor, Guid caseId, Guid evidenceId, CancellationToken cancellationToken)
    {
        var item = await loader.RequireForMemberAsync(actor, caseId, cancellationToken);
        await writer.RemoveAsync(item, actor, evidenceId, cancellationToken);
        return await RespondAsync(item, cancellationToken);
    }

    public async Task<VerificationCaseResponse> SubmitAsync(VerificationActor actor, Guid caseId, CancellationToken cancellationToken)
    {
        var item = await loader.RequireForMemberAsync(actor, caseId, cancellationToken);
        await loader.RequireEvidenceAsync(item, cancellationToken);
        await requester.SubmitAsync(item, cancellationToken);
        recorder.Audit(item, actor.UserId, VerificationAuditActions.Submitted);
        recorder.Raise(VerificationEventTypes.Submitted, item);
        return await CommitAsync(item, cancellationToken);
    }

    public async Task<VerificationCaseResponse> WithdrawAsync(VerificationActor actor, Guid caseId, CancellationToken cancellationToken)
    {
        var item = await loader.RequireForMemberAsync(actor, caseId, cancellationToken);
        await closer.WithdrawAsync(item, actor.UserId, VerificationReasonCodes.WithdrawnByMember, cancellationToken);
        return await CommitAsync(item, cancellationToken);
    }

    public async Task<VerificationCaseResponse> AppealAsync(VerificationActor actor, Guid caseId, AppealVerificationRequest request, CancellationToken cancellationToken)
    {
        var item = await loader.RequireForMemberAsync(actor, caseId, cancellationToken);
        var description = request.Description.TrimToNull() is { Length: <= VerificationAppeal.MaximumLength } text ? text : throw VerificationErrors.Invalid("appeal_text_required", "Tell us in up to 1,000 characters why the decision is wrong.");
        item.Appeal(recorder.Now);
        records.Add(VerificationAppeal.Open(item.Id, actor.UserId, description, recorder.Now));
        recorder.Audit(item, actor.UserId, VerificationAuditActions.Appealed);
        return await CommitAsync(item, cancellationToken);
    }

    private async Task<VerificationCaseResponse> CommitAsync(VerificationCase item, CancellationToken cancellationToken)
    {
        await committer.CommitAsync(cancellationToken);
        return await RespondAsync(item, cancellationToken);
    }

    private async Task<VerificationCaseResponse> RespondAsync(VerificationCase item, CancellationToken cancellationToken) =>
        item.MapToResponse(await loader.ListEvidenceAsync(item, cancellationToken), recorder.Now);
}
