using Matrimony.SharedKernel;
using Matrimony.Verification.BusinessLogicServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Verification.Api.Controllers;

[ApiController]
[Route("api/verification")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Verification")]
public sealed class VerificationController(IVerificationRequestService service) : ControllerBase
{
    [HttpGet]
    public async Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        Results.Ok(await service.ListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<IResult> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await service.FindAsync(id, cancellationToken) is { } response
                    ? Results.Ok(response)
                    : Results.NotFound();

    [HttpPost]
    public async Task<IResult> CreateAsync(CancellationToken cancellationToken)
    {
                var response = await service.CreateAsync(cancellationToken);
                return Results.Created($"/api/verification/{response.Id}", response);
            }

    [HttpGet("statistics")]
    public async Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        Results.Ok(await service.CalculateStatisticsAsync(cancellationToken));
}
