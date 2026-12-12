using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.Domain.Rules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Tenant.Api.Controllers;

[ApiController]
[Route("api/tenants")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Tenant")]
public sealed class TenantAdministrationController(ITenantAdministrationService service) : ControllerBase
{
    [HttpGet("manage")]
    [RequirePermission(TenantPermissions.ViewPlatform)]
    public Task<IResult> ListAsync(string? status, CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), status, cancellationToken).ToOkAsync();

    [HttpGet("current")]
    public Task<IResult> ReadCurrentAsync(CancellationToken cancellationToken) =>
        service.ReadCurrentAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("{id:guid}/details")]
    public Task<IResult> ReadDetailsAsync(Guid id, CancellationToken cancellationToken) =>
        service.ReadDetailsAsync(User.ReadUserId(), id, cancellationToken).ToOkAsync();

    [HttpPut("{id:guid}")]
    public Task<IResult> UpdateAsync(Guid id, UpdateTenantRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(User.ReadUserId(), id, request, cancellationToken).ToOkAsync();

    [HttpGet("{id:guid}/history")]
    public Task<IResult> ListHistoryAsync(Guid id, CancellationToken cancellationToken) =>
        service.ListHistoryAsync(User.ReadUserId(), id, cancellationToken).ToOkAsync();

    [HttpGet("{id:guid}/audit")]
    public Task<IResult> ListAuditAsync(Guid id, CancellationToken cancellationToken) =>
        service.ListAuditAsync(User.ReadUserId(), id, cancellationToken).ToOkAsync();

    [HttpGet("{id:guid}/provisioning")]
    public Task<IResult> ReadProvisioningAsync(Guid id, CancellationToken cancellationToken) =>
        service.ReadProvisioningAsync(User.ReadUserId(), id, cancellationToken).ToOkAsync();
}
