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
[Route("api/privacy-safety/admin/restrictions")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("PrivacySafety")]
public sealed class RestrictionController(IRestrictionService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(PrivacySafetyPermissions.ModerationView)]
    public Task<IResult> ListForSubjectAsync(Guid subjectUserId, CancellationToken cancellationToken) =>
        service.ListForSubjectAsync(subjectUserId, cancellationToken).ToOkAsync();

    [HttpGet("pending")]
    [RequirePermission(PrivacySafetyPermissions.ModerationAction)]
    public Task<IResult> ListPendingApprovalAsync(CancellationToken cancellationToken) =>
        service.ListPendingApprovalAsync(cancellationToken).ToOkAsync();

    [HttpPost("{restrictionId:guid}/review")]
    [RequirePermission(PrivacySafetyPermissions.ModerationAction)]
    public Task<IResult> ReviewAsync(Guid restrictionId, ReviewRestrictionRequest request, CancellationToken cancellationToken) =>
        service.ReviewAsync(User.ReadUserId(), restrictionId, request, cancellationToken).ToOkAsync();

    [HttpPost("{restrictionId:guid}/lift")]
    [RequirePermission(PrivacySafetyPermissions.ModerationAction)]
    public Task<IResult> LiftAsync(Guid restrictionId, CancellationToken cancellationToken) =>
        service.LiftAsync(User.ReadUserId(), restrictionId, cancellationToken).ToOkAsync();

    [HttpPost("{restrictionId:guid}/appeal-decision")]
    [RequirePermission(PrivacySafetyPermissions.ModerationAppealReview)]
    public Task<IResult> DecideAppealAsync(Guid restrictionId, DecideAppealRequest request, CancellationToken cancellationToken) =>
        service.DecideAppealAsync(User.ReadUserId(), restrictionId, request, cancellationToken).ToOkAsync();
}
