using Matrimony.Endpoints;
using Matrimony.Verification.Api.Helpers;
using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.DTOs.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Verification.Api.Controllers;

public abstract class VerificationCentreControllerBase(IVerificationCentreService service) : ControllerBase
{
    private const long MaximumRequestBytes = VerificationPolicy.MaximumEvidenceBytes + 64 * 1024;

    protected abstract VerificationActor Actor { get; }

    [HttpGet]
    [EndpointSummary("Lists the available checks and the member's requests.")]
    public Task<IResult> OpenAsync(CancellationToken cancellationToken) =>
        service.OpenAsync(Actor.MemberUserId, cancellationToken).ToOkAsync();

    [HttpPost("cases")]
    [EndpointSummary("Asks for a check, with consent to how the document is used.")]
    public Task<IResult> RequestAsync(RequestVerificationRequest request, CancellationToken cancellationToken) =>
        service.RequestAsync(Actor, request, cancellationToken).ToOkAsync();

    [HttpPost("cases/{caseId:guid}/evidence")]
    [RequestSizeLimit(MaximumRequestBytes)]
    [EndpointSummary("Adds a private document to a check.")]
    public Task<IResult> AddEvidenceAsync(Guid caseId, IFormFile file, CancellationToken cancellationToken) =>
        service.AddEvidenceAsync(Actor, caseId, file.ToUpload(), cancellationToken).ToOkAsync();

    [HttpDelete("cases/{caseId:guid}/evidence/{evidenceId:guid}")]
    [EndpointSummary("Deletes a document before the check is sent for review.")]
    public Task<IResult> RemoveEvidenceAsync(Guid caseId, Guid evidenceId, CancellationToken cancellationToken) =>
        service.RemoveEvidenceAsync(Actor, caseId, evidenceId, cancellationToken).ToOkAsync();

    [HttpPost("cases/{caseId:guid}/submit")]
    [EndpointSummary("Sends the check for review.")]
    public Task<IResult> SubmitAsync(Guid caseId, CancellationToken cancellationToken) =>
        service.SubmitAsync(Actor, caseId, cancellationToken).ToOkAsync();

    [HttpPost("cases/{caseId:guid}/withdraw")]
    [EndpointSummary("Withdraws a check and deletes its documents.")]
    public Task<IResult> WithdrawAsync(Guid caseId, CancellationToken cancellationToken) =>
        service.WithdrawAsync(Actor, caseId, cancellationToken).ToOkAsync();

    [HttpPost("cases/{caseId:guid}/appeal")]
    [EndpointSummary("Asks a second reviewer to look at the decision.")]
    public Task<IResult> AppealAsync(Guid caseId, AppealVerificationRequest request, CancellationToken cancellationToken) =>
        service.AppealAsync(Actor, caseId, request, cancellationToken).ToOkAsync();
}
