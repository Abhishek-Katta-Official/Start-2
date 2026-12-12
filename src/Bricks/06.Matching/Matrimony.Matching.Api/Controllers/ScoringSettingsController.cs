using Matrimony.Endpoints;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matching.Api.Controllers;

[ApiController]
[Route("api/matching/weights")]
[Tags("Matching")]
public sealed class ScoringSettingsController(IMatchScoringSettingsService service) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> ReadAsync(CancellationToken cancellationToken) =>
        service.ReadAsync(cancellationToken).ToOkAsync();

    [HttpPut]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<IResult> UpdateAsync(MatchScoringSettingsRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(request, cancellationToken).ToOkAsync();
}
