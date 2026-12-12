using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Admin.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Tags("Admin")]
public sealed class ConfigurationController(IConfigurationService service) : ControllerBase
{
    [HttpGet("configuration")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken).ToOkAsync();

    [HttpGet("configuration/{area}/{key}")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<IResult> FindAsync(string area, string key, CancellationToken cancellationToken) =>
        service.FindAsync(area, key, cancellationToken).ToOkOrNotFoundAsync();

    [HttpPut("configuration/{area}/{key}")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<IResult> SaveDraftAsync(string area, string key, SaveConfigurationRequest request, CancellationToken cancellationToken) =>
        service.SaveDraftAsync(area, key, request, cancellationToken).ToOkAsync();

    [HttpPost("configuration/{area}/{key}/publish")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<IResult> PublishAsync(string area, string key, CancellationToken cancellationToken) =>
        service.PublishAsync(area, key, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("configuration/{area}/{key}/discard")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<IResult> DiscardDraftAsync(string area, string key, CancellationToken cancellationToken) =>
        service.DiscardDraftAsync(area, key, cancellationToken).ToOkAsync();

    [HttpGet("portal-ui/{portal}")]
    [AllowAnonymous]
    public Task<IResult> ReadPublishedPortalUiAsync(string portal, CancellationToken cancellationToken) =>
        service.ReadPublishedPortalUiAsync(portal, cancellationToken).ToOkOrNotFoundAsync();
}
