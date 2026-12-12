using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matchmaker.Api.Controllers;

[ApiController]
[Route("api/matchmakers")]
[Tags("Matchmaker")]
public sealed class MatchmakerController(IMatchmakerStaffService service) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> ListActiveAsync(Guid? branchId, CancellationToken cancellationToken) =>
        Results.Ok(await service.ListActiveAsync(branchId, cancellationToken));

    [HttpGet("me")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public async Task<IResult> FindByUserAsync(CancellationToken cancellationToken) =>
        await service.FindByUserAsync(User.ReadUserId(), cancellationToken) is { } response
                    ? Results.Ok(response)
                    : Results.NotFound();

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
