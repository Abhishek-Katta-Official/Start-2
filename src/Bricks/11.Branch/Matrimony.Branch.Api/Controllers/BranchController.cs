using Matrimony.Branch.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Branch.Api.Controllers;

[ApiController]
[Route("api/branches")]
[Tags("Branch")]
public sealed class BranchController(IBureauBranchService service) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> ListActiveAsync(CancellationToken cancellationToken) =>
        Results.Ok(await service.ListActiveAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IResult> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await service.FindAsync(id, cancellationToken) is { } response
                    ? Results.Ok(response)
                    : Results.NotFound();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public async Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        Results.Ok(await service.CalculateStatisticsAsync(cancellationToken));
}
