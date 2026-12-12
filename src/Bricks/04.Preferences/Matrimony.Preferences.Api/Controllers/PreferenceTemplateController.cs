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
[Route("api/preferences/templates")]
[Tags("Preferences")]
public sealed class PreferenceTemplateController(IPreferenceTemplateService service) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("{templateId:guid}")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> FindAsync(Guid templateId, CancellationToken cancellationToken) =>
        service.FindAsync(templateId, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost]
    [RequirePermission(PreferencePermissions.TemplateManage)]
    public Task<IResult> CreateAsync(PreferenceTemplateRequest request, CancellationToken cancellationToken) =>
        service.CreateAsync(request, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPut("{templateId:guid}")]
    [RequirePermission(PreferencePermissions.TemplateManage)]
    public Task<IResult> UpdateAsync(Guid templateId, PreferenceTemplateRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(templateId, request, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("{templateId:guid}/publish")]
    [RequirePermission(PreferencePermissions.TemplateManage)]
    public Task<IResult> PublishAsync(Guid templateId, CancellationToken cancellationToken) =>
        service.PublishAsync(templateId, User.ReadUserId(), cancellationToken).ToOkAsync();
}
