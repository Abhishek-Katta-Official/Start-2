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
public sealed class DataSubjectRequestController(IDataSubjectRequestService service) : ControllerBase
{
    [HttpPost("data-subject-requests")]
    public Task<IResult> CreateAsync(CreateDataSubjectRequest request, CancellationToken cancellationToken) =>
        service.CreateAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpGet("data-subject-requests")]
    public Task<IResult> ListMineAsync(CancellationToken cancellationToken) =>
        service.ListMineAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("data-subject-requests/{requestId:guid}/cancel")]
    public Task<IResult> CancelAsync(Guid requestId, CancellationToken cancellationToken) =>
        service.CancelAsync(User.ReadUserId(), requestId, cancellationToken).ToOkAsync();

    [HttpGet("admin/data-subject-requests")]
    [RequirePermission(PrivacySafetyPermissions.DataRequestProcess)]
    public Task<IResult> ListOpenAsync(CancellationToken cancellationToken) =>
        service.ListOpenAsync(cancellationToken).ToOkAsync();

    [HttpPost("admin/data-subject-requests/{requestId:guid}/status")]
    [RequirePermission(PrivacySafetyPermissions.DataRequestProcess)]
    public Task<IResult> MoveAsync(Guid requestId, MoveDataSubjectRequest request, CancellationToken cancellationToken) =>
        service.MoveAsync(User.ReadUserId(), requestId, request, cancellationToken).ToOkAsync();
}
