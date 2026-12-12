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
public sealed class PrivacyOversightController(IPrivacyOversightService service) : ControllerBase
{
    [HttpGet("admin/audit")]
    [RequirePermission(PrivacySafetyPermissions.AuditView)]
    public Task<IResult> ListAuditAsync(Guid? subjectUserId, int? take, CancellationToken cancellationToken) =>
        service.ListAuditAsync(subjectUserId, take, cancellationToken).ToOkAsync();

    [HttpGet("admin/decisions")]
    [RequirePermission(PrivacySafetyPermissions.AuditView)]
    public Task<IResult> DecideAsync(Guid actorUserId, Guid subjectUserId, string action, CancellationToken cancellationToken) =>
        service.DecideAsync(actorUserId, subjectUserId, action, cancellationToken).ToOkAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken).ToOkAsync();
}
