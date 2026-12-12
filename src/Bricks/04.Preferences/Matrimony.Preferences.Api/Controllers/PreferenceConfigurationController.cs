using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Preferences.Api.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Preferences.Api.Controllers;

[ApiController]
[Route("api/preferences/configuration")]
[Tags("Preferences")]
public sealed class PreferenceConfigurationController(IPreferenceConfigurationService service) : ControllerBase
{
    [HttpGet("fields")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ReadEffectiveAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        service.ReadEffectiveAsync(tenantId, branchId, cancellationToken).ToOkAsync();

    [HttpGet("sections")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public IResult ListSections() =>
        Results.Ok(service.ListSections());

    [HttpGet("{scope}")]
    [RequirePermission(PreferencePermissions.ConfigView)]
    public Task<IResult> ReadScopeAsync(string scope, Guid? scopeId, CancellationToken cancellationToken) =>
        service.ReadScopeAsync(scope, scopeId, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPut("{scope}")]
    [RequirePermission(PreferencePermissions.ConfigManage)]
    public Task<IResult> ReplaceScopeAsync(string scope, Guid? scopeId, ReplacePreferenceFieldOverridesRequest request, CancellationToken cancellationToken) =>
        service.ReplaceScopeAsync(scope, scopeId, request, User.ReadUserId(), cancellationToken).ToOkAsync();
}
