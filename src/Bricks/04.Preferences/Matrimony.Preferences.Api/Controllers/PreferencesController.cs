using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Preferences.Api.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Preferences.Api.Controllers;

[ApiController]
[Route("api/preferences")]
[Tags("Preferences")]
public sealed class PreferencesController(IPartnerPreferenceService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(PreferencePermissions.View)]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken).ToOkAsync();

    [HttpGet("shared/{ownerUserId:guid}")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> FindSharedAsync(Guid ownerUserId, CancellationToken cancellationToken) =>
        service.FindSharedAsync(ownerUserId, cancellationToken).ToOkOrNotFoundAsync();
}
