using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Identity.Api.Controllers;

[ApiController]
[Route("api/identity/users/{userId:guid}")]
[Tags("Identity")]
public sealed class UserAccessController(IUserAccessService service) : ControllerBase
{
    [HttpGet("effective-permissions")]
    [RequirePermission(PermissionCodes.PermissionView)]
    public Task<IResult> ReadEffectiveAsync(Guid userId, CancellationToken cancellationToken) =>
        service.ReadEffectiveAsync(userId, cancellationToken).ToOkAsync();

    [HttpPost("roles")]
    [RequirePermission(PermissionCodes.RoleAssign)]
    public Task<IResult> AssignRoleAsync(Guid userId, AssignRoleRequest request, CancellationToken cancellationToken) =>
        service.AssignRoleAsync(userId, User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpDelete("roles/{assignmentId:guid}")]
    [RequirePermission(PermissionCodes.RoleAssign)]
    public Task<IResult> RevokeRoleAsync(Guid userId, Guid assignmentId, CancellationToken cancellationToken) =>
        service.RevokeRoleAsync(userId, assignmentId, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("permissions")]
    [RequirePermission(PermissionCodes.PermissionAssign)]
    public Task<IResult> AddOverrideAsync(Guid userId, PermissionOverrideRequest request, CancellationToken cancellationToken) =>
        service.AddOverrideAsync(userId, User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpDelete("permissions/{overrideId:guid}")]
    [RequirePermission(PermissionCodes.PermissionAssign)]
    public Task<IResult> RevokeOverrideAsync(Guid userId, Guid overrideId, CancellationToken cancellationToken) =>
        service.RevokeOverrideAsync(userId, overrideId, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("tenant-access")]
    [RequirePermission(PermissionCodes.TenantAccessManage)]
    public Task<IResult> GrantTenantAccessAsync(Guid userId, TenantAccessRequest request, CancellationToken cancellationToken) =>
        service.GrantTenantAccessAsync(userId, User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpDelete("tenant-access/{accessId:guid}")]
    [RequirePermission(PermissionCodes.TenantAccessManage)]
    public Task<IResult> RevokeTenantAccessAsync(Guid userId, Guid accessId, CancellationToken cancellationToken) =>
        service.RevokeTenantAccessAsync(userId, accessId, User.ReadUserId(), cancellationToken).ToOkAsync();
}
