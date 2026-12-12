using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.DTOs.Requests;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Rules;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Tenant.Api.Controllers;

[ApiController]
[Route("api/tenants")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Tenant")]
public sealed class TenantLifecycleController(ITenantProvisioningService tenantProvisioningService, ITenantLifecycleService tenantLifecycleService) : ControllerBase
{
    [HttpPost]
    [RequirePermission(TenantPermissions.Create)]
    public Task<IResult> CreateAsync(CreateTenantRequest request, CancellationToken cancellationToken) =>
        tenantProvisioningService.CreateAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/provisioning/resume")]
    [RequirePermission(TenantPermissions.Create)]
    public Task<IResult> ResumeAsync(Guid id, CancellationToken cancellationToken) =>
        tenantProvisioningService.ResumeAsync(User.ReadUserId(), id, cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/activate")]
    [RequirePermission(TenantPermissions.Activate)]
    public Task<IResult> ChangeStatusAsync(Guid id, TenantLifecycleRequest request, CancellationToken cancellationToken) =>
        tenantLifecycleService.ChangeStatusAsync(User.ReadUserId(), id, TenantLifecycleAction.Activate, request, cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/suspend")]
    [RequirePermission(TenantPermissions.Suspend)]
    public Task<IResult> ChangeStatusTenantsSuspendAsync(Guid id, TenantLifecycleRequest request, CancellationToken cancellationToken) =>
        tenantLifecycleService.ChangeStatusAsync(User.ReadUserId(), id, TenantLifecycleAction.Suspend, request, cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/reactivate")]
    [RequirePermission(TenantPermissions.Reactivate)]
    public Task<IResult> ChangeStatusTenantsReactivateAsync(Guid id, TenantLifecycleRequest request, CancellationToken cancellationToken) =>
        tenantLifecycleService.ChangeStatusAsync(User.ReadUserId(), id, TenantLifecycleAction.Reactivate, request, cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/close")]
    [RequirePermission(TenantPermissions.Close)]
    public Task<IResult> ChangeStatusTenantsCloseAsync(Guid id, TenantLifecycleRequest request, CancellationToken cancellationToken) =>
        tenantLifecycleService.ChangeStatusAsync(User.ReadUserId(), id, TenantLifecycleAction.RequestClosure, request, cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/closure/complete")]
    [RequirePermission(TenantPermissions.Close)]
    public Task<IResult> ChangeStatusClosureCompleteAsync(Guid id, TenantLifecycleRequest request, CancellationToken cancellationToken) =>
        tenantLifecycleService.ChangeStatusAsync(User.ReadUserId(), id, TenantLifecycleAction.CompleteClosure, request, cancellationToken).ToOkAsync();
}
