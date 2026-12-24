using Matrimony.Endpoints;
using Matrimony.Endpoints.Authorization;
using Matrimony.SharedKernel;
using Matrimony.Verification.Api.Helpers;
using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Verification.Api.Controllers;

[ApiController]
[Route("api/verification/admin")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Verification")]
public sealed class VerificationReviewController(IVerificationReviewService service) : ControllerBase
{
    [HttpGet("queue")]
    [RequirePermission(VerificationPermissions.ReviewQueue)]
    [EndpointSummary("Lists checks waiting for review in the caller's scope.")]
    public Task<IResult> ListQueueAsync(CancellationToken cancellationToken) =>
        service.ListQueueAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("cases/{caseId:guid}")]
    [RequirePermission(VerificationPermissions.ReviewQueue)]
    [EndpointSummary("Opens one check for a reviewer.")]
    public Task<IResult> OpenAsync(Guid caseId, CancellationToken cancellationToken) =>
        service.OpenAsync(User.ReadUserId(), caseId, cancellationToken).ToOkAsync();

    [HttpPost("cases/{caseId:guid}/claim")]
    [RequirePermission(VerificationPermissions.ReviewAssign)]
    [EndpointSummary("Starts the review as the caller.")]
    public Task<IResult> ClaimAsync(Guid caseId, CancellationToken cancellationToken) =>
        service.ClaimAsync(User.ReadUserId(), caseId, cancellationToken).ToOkAsync();

    [HttpGet("cases/{caseId:guid}/evidence/{evidenceId:guid}/content")]
    [RequirePermission(VerificationPermissions.EvidenceView)]
    [EndpointSummary("Streams a private document to the assigned reviewer and records the view.")]
    public Task<IResult> OpenEvidenceAsync(Guid caseId, Guid evidenceId, CancellationToken cancellationToken) =>
        service.OpenEvidenceAsync(User.ReadUserId(), caseId, evidenceId, cancellationToken).ToPrivateFileAsync(Response);

    [HttpPost("cases/{caseId:guid}/decision")]
    [RequirePermission(VerificationPermissions.DecisionMake)]
    [EndpointSummary("Approves, rejects, marks inconclusive or asks for more.")]
    public Task<IResult> DecideAsync(Guid caseId, DecideVerificationRequest request, CancellationToken cancellationToken) =>
        service.DecideAsync(User.ReadUserId(), caseId, request, cancellationToken).ToOkAsync();

    [HttpGet("cases/{caseId:guid}/audit")]
    [RequirePermission(VerificationPermissions.AuditView)]
    [EndpointSummary("Lists who did what on a check, including every document view.")]
    public Task<IResult> ListAuditAsync(Guid caseId, CancellationToken cancellationToken) =>
        service.ListAuditAsync(User.ReadUserId(), caseId, cancellationToken).ToOkAsync();
}
