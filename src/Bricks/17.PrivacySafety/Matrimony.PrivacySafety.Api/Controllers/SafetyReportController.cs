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
public sealed class SafetyReportController(ISafetyReportService safetyReportService, IRestrictionService restrictionService) : ControllerBase
{
    [HttpPost("reports")]
    public Task<IResult> SubmitAsync(SubmitSafetyReportRequest request, CancellationToken cancellationToken) =>
        safetyReportService.SubmitAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpGet("reports")]
    public Task<IResult> ListMineAsync(CancellationToken cancellationToken) =>
        safetyReportService.ListMineAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("reports/{reportId:guid}")]
    public Task<IResult> FindMineAsync(Guid reportId, CancellationToken cancellationToken) =>
        safetyReportService.FindMineAsync(User.ReadUserId(), reportId, cancellationToken).ToOkAsync();

    [HttpGet("restrictions")]
    public Task<IResult> ListMinePrivacySafetyRestrictionsAsync(CancellationToken cancellationToken) =>
        restrictionService.ListMineAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("restrictions/{restrictionId:guid}/appeal")]
    public Task<IResult> AppealAsync(Guid restrictionId, SubmitAppealRequest request, CancellationToken cancellationToken) =>
        restrictionService.AppealAsync(User.ReadUserId(), restrictionId, request, cancellationToken).ToOkAsync();
}
