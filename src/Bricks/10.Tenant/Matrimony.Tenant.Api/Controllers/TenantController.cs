using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Tenant.Api.Controllers;

[ApiController]
[Route("api/tenants")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Tenant")]
public sealed class TenantController(IBureauTenantService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> ListActiveAsync(CancellationToken cancellationToken) =>
        service.ListActiveAsync(cancellationToken).ToOkAsync();

    [HttpGet("{id:guid}")]
    public Task<IResult> FindAsync(Guid id, CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken).ToOkOrNotFoundAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken).ToOkAsync();
}
