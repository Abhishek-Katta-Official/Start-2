using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.Branch.DTOs.Responses;
using Matrimony.Endpoints.Controllers;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Branch.Api.Controllers;

[ApiController]
[Route("api/branches")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Branch")]
public sealed class BranchController(IBureauBranchService service) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lists the branches open for members, with their opening hours.")]
    public Task<IReadOnlyList<BureauBranchResponse>> ListActiveAsync(CancellationToken cancellationToken) =>
        service.ListActiveAsync(cancellationToken);

    [HttpGet("{id:guid}")]
    [EndpointSummary("Reads one branch that is open for members.")]
    public Task<ActionResult<BureauBranchResponse>> FindAsync(Guid id, CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken).ToOkOrNotFoundResultAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    [EndpointSummary("Counts branches by status.")]
    public Task<BureauBranchStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
