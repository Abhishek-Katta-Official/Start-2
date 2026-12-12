using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.PrivacySafety.Api.Controllers;

[ApiController]
[Route("api/privacy-safety")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("PrivacySafety")]
public sealed class ConsentController(IConsentService service) : ControllerBase
{
    [HttpGet("consents/purposes")]
    public Task<IResult> ListPurposesAsync(CancellationToken cancellationToken) =>
        service.ListPurposesAsync(cancellationToken).ToOkAsync();

    [HttpGet("consents")]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("consents")]
    public Task<IResult> CaptureAsync(CaptureConsentRequest request, CancellationToken cancellationToken) =>
        service.CaptureAsync(User.ReadUserId(), User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("consents/{recordId:guid}/withdraw")]
    public Task<IResult> WithdrawAsync(Guid recordId, CancellationToken cancellationToken) =>
        service.WithdrawAsync(User.ReadUserId(), recordId, cancellationToken).ToOkAsync();

    [HttpGet("members/{memberUserId:guid}/consents")]
    [RequirePermission(PrivacySafetyPermissions.ConsentView)]
    public Task<IResult> ListMembersConsentsAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        service.ListAsync(memberUserId, cancellationToken).ToOkAsync();

    [HttpPost("members/{memberUserId:guid}/consents")]
    [RequirePermission(PrivacySafetyPermissions.ConsentGrant)]
    public Task<IResult> CaptureMembersConsentsAsync(Guid memberUserId, CaptureConsentRequest request, CancellationToken cancellationToken) =>
        service.CaptureAsync(User.ReadUserId(), memberUserId, request, cancellationToken).ToOkAsync();

    [HttpPost("admin/consents/purposes/{purposeCode}/texts")]
    [RequirePermission(PrivacySafetyPermissions.PolicyManage)]
    public Task<IResult> PublishTextAsync(string purposeCode, PublishConsentTextRequest request, CancellationToken cancellationToken) =>
        service.PublishTextAsync(User.ReadUserId(), purposeCode, request, cancellationToken).ToOkAsync();
}
