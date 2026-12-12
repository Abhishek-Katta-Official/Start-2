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
[Route("api/privacy-safety/preferences")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("PrivacySafety")]
public sealed class PrivacyPreferenceController(IPrivacyPreferenceService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> ReadAsync(CancellationToken cancellationToken) =>
        service.ReadAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPut]
    public Task<IResult> UpdateAsync(UpdatePrivacyPreferencesRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();
}
