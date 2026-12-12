using Matrimony.Endpoints;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matching.Api.Controllers;

[ApiController]
[Route("api/matching")]
[Tags("Matching")]
public sealed class MatchCandidateController(IMatchCandidateService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken).ToOkAsync();

    [HttpGet("{id:guid}")]
    public Task<IResult> FindAsync(Guid id, CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken).ToOkOrNotFoundAsync();

    [HttpPost]
    public async Task<IResult> CreateAsync(CancellationToken cancellationToken)
    {
                var response = await service.CreateAsync(cancellationToken);
                return Results.Created($"/api/matching/{response.Id}", response);
            }

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken).ToOkAsync();
}
