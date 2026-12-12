using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Shortlist.Api.Controllers;

[ApiController]
[Route("api/shortlists")]
[Tags("Shortlist")]
public sealed class ShortlistSettingsController(IShortlistSettingsService shortlistSettingsService, IShortlistService shortlistService) : ControllerBase
{
    [HttpGet("settings")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ReadAsync(CancellationToken cancellationToken) =>
        shortlistSettingsService.ReadAsync(cancellationToken).ToOkAsync();

    [HttpPut("settings")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<IResult> UpdateAsync(ShortlistSettingsRequest request, CancellationToken cancellationToken) =>
        shortlistSettingsService.UpdateAsync(request, cancellationToken).ToOkAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        shortlistService.CalculateStatisticsAsync(cancellationToken).ToOkAsync();
}
