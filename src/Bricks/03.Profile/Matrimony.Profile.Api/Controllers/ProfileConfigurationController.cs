using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

[ApiController]
[Route("api/profiles/configuration")]
[Tags("Profile")]
public sealed class ProfileConfigurationController(IProfileConfigurationService service) : ControllerBase
{
    [HttpGet("fields")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ListEffectiveAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        service.ListEffectiveAsync(tenantId, branchId, cancellationToken).ToOkAsync();

    [HttpGet("{scope}")]
    [RequirePermission(ProfilePermissions.ConfigView)]
    public Task<IResult> ReadScopeAsync(string scope, Guid? scopeId, CancellationToken cancellationToken) =>
        service.ReadScopeAsync(scope, scopeId, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPut("{scope}")]
    [RequirePermission(ProfilePermissions.ConfigManage)]
    public Task<IResult> ReplaceScopeAsync(string scope, Guid? scopeId, ReplaceFieldOverridesRequest request, CancellationToken cancellationToken) =>
        service.ReplaceScopeAsync(scope, scopeId, request, User.ReadUserId(), cancellationToken).ToOkAsync();
}
