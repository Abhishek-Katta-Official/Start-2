using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Member.Api.Controllers;

[ApiController]
[Route("api/members")]
[Tags("Member")]
public sealed class MemberAdministrationController(IMemberAdministrationService service) : ControllerBase
{
    [HttpGet("sources")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ListSourcesAsync(CancellationToken cancellationToken) =>
        service.ListSourcesAsync(cancellationToken).ToOkAsync();

    [HttpPost("sources")]
    [RequirePermission("MEMBER.SOURCE.MANAGE")]
    public Task<IResult> CreateSourceAsync(SaveSourceRequest request, CancellationToken cancellationToken) =>
        service.CreateSourceAsync(request, cancellationToken).ToOkAsync();

    [HttpPatch("sources/{sourceId:guid}")]
    [RequirePermission("MEMBER.SOURCE.MANAGE")]
    public Task<IResult> UpdateSourceAsync(Guid sourceId, SaveSourceRequest request, CancellationToken cancellationToken) =>
        service.UpdateSourceAsync(sourceId, request, cancellationToken).ToOkAsync();

    [HttpGet("tags")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ListTagsAsync(CancellationToken cancellationToken) =>
        service.ListTagsAsync(cancellationToken).ToOkAsync();

    [HttpPost("tags")]
    [RequirePermission("MEMBER.TAG.MANAGE")]
    public Task<IResult> CreateTagAsync(SaveTagRequest request, CancellationToken cancellationToken) =>
        service.CreateTagAsync(request, cancellationToken).ToOkAsync();

    [HttpPatch("tags/{tagId:guid}")]
    [RequirePermission("MEMBER.TAG.MANAGE")]
    public Task<IResult> UpdateTagAsync(Guid tagId, SaveTagRequest request, CancellationToken cancellationToken) =>
        service.UpdateTagAsync(tagId, request, cancellationToken).ToOkAsync();

    [HttpGet("configuration/number-sequences")]
    [RequirePermission("MEMBER.CONFIG.MANAGE")]
    public Task<IResult> ListSequencesAsync(CancellationToken cancellationToken) =>
        service.ListSequencesAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("configuration/number-sequences")]
    [RequirePermission("MEMBER.CONFIG.MANAGE")]
    public Task<IResult> SaveSequenceAsync(SaveSequenceRequest request, CancellationToken cancellationToken) =>
        service.SaveSequenceAsync(User.ReadUserId(), null, request, cancellationToken).ToOkAsync();

    [HttpPut("configuration/number-sequences/{sequenceId:guid}")]
    [RequirePermission("MEMBER.CONFIG.MANAGE")]
    public Task<IResult> SaveSequenceConfigurationNumberSequencesAsync(Guid sequenceId, SaveSequenceRequest request, CancellationToken cancellationToken) =>
        service.SaveSequenceAsync(User.ReadUserId(), sequenceId, request, cancellationToken).ToOkAsync();

    [HttpGet("configuration/fields")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ReadFieldConfigurationAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        service.ReadFieldConfigurationAsync(tenantId, branchId, cancellationToken).ToOkAsync();

    [HttpGet("configuration/field-settings")]
    [RequirePermission("MEMBER.CONFIG.MANAGE")]
    public Task<IResult> ListFieldSettingsAsync(string scope, Guid? scopeId, CancellationToken cancellationToken) =>
        service.ListFieldSettingsAsync(scope, scopeId, cancellationToken).ToOkAsync();

    [HttpPut("configuration/field-settings")]
    [RequirePermission("MEMBER.CONFIG.MANAGE")]
    public Task<IResult> SaveFieldSettingsAsync(SaveFieldSettingsRequest request, CancellationToken cancellationToken) =>
        service.SaveFieldSettingsAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();
}
