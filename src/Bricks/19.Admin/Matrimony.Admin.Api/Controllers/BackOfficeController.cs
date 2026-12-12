using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Admin.Api.Controllers;

[ApiController]
[Route("api/admin/back-office")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
[Tags("Admin")]
public sealed class BackOfficeController(IBackOfficeService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken).ToOkAsync();

    [HttpPost]
    public Task<IResult> OpenAsync(OpenBackOfficeCaseRequest request, CancellationToken cancellationToken) =>
        service.OpenAsync(request, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/{decision}")]
    public Task<IResult> DecideAsync(Guid id, string decision, DecideBackOfficeCaseRequest request, CancellationToken cancellationToken) =>
        service.DecideAsync(id, decision, request, User.ReadUserId(), cancellationToken).ToOkAsync();
}
