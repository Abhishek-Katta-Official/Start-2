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
[Route("api/privacy-safety/admin/moderation")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("PrivacySafety")]
public sealed class ModerationController(IModerationService service) : ControllerBase
{
    [HttpGet("queue")]
    [RequirePermission(PrivacySafetyPermissions.ModerationView)]
    public Task<IResult> ListQueueAsync(string? status, CancellationToken cancellationToken) =>
        service.ListQueueAsync(status, cancellationToken).ToOkAsync();

    [HttpGet("{caseId:guid}")]
    [RequirePermission(PrivacySafetyPermissions.ModerationView)]
    public Task<IResult> OpenAsync(Guid caseId, CancellationToken cancellationToken) =>
        service.OpenAsync(User.ReadUserId(), caseId, cancellationToken).ToOkAsync();

    [HttpPost("{caseId:guid}/assign")]
    [RequirePermission(PrivacySafetyPermissions.ModerationAssign)]
    public Task<IResult> AssignAsync(Guid caseId, AssignModerationCaseRequest request, CancellationToken cancellationToken) =>
        service.AssignAsync(User.ReadUserId(), caseId, request, cancellationToken).ToOkAsync();

    [HttpPost("{caseId:guid}/notes")]
    [RequirePermission(PrivacySafetyPermissions.ModerationAction)]
    public Task<IResult> AddNoteAsync(Guid caseId, AddModerationNoteRequest request, CancellationToken cancellationToken) =>
        service.AddNoteAsync(User.ReadUserId(), caseId, request, cancellationToken).ToOkAsync();

    [HttpPost("{caseId:guid}/actions")]
    [RequirePermission(PrivacySafetyPermissions.ModerationAction)]
    public Task<IResult> TakeActionAsync(Guid caseId, TakeModerationActionRequest request, CancellationToken cancellationToken) =>
        service.TakeActionAsync(User.ReadUserId(), caseId, request, cancellationToken).ToOkAsync();
}
