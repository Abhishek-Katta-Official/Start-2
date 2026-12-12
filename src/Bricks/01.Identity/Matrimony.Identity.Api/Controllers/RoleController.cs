using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.Domain.Catalogue;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Identity.Api.Controllers;

[ApiController]
[Route("api/identity")]
[Tags("Identity")]
public sealed class RoleController(IRoleService service) : ControllerBase
{
    [HttpGet("roles")]
    [RequirePermission(PermissionCodes.RoleView)]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(cancellationToken).ToOkAsync();

    [HttpGet("permissions")]
    [RequirePermission(PermissionCodes.PermissionView)]
    public Task<IResult> ListPermissionsAsync(CancellationToken cancellationToken) =>
        service.ListPermissionsAsync(cancellationToken).ToOkAsync();

    [HttpPost("roles")]
    [RequirePermission(PermissionCodes.RoleCreate)]
    public Task<IResult> CreateAsync(SaveRoleRequest request, CancellationToken cancellationToken) =>
        service.CreateAsync(request, cancellationToken).ToOkAsync();

    [HttpPut("roles/{roleId:guid}")]
    [RequirePermission(PermissionCodes.RoleUpdate)]
    public Task<IResult> UpdateAsync(Guid roleId, SaveRoleRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(roleId, request, cancellationToken).ToOkAsync();

    [HttpPut("roles/{roleId:guid}/permissions")]
    [RequirePermission(PermissionCodes.RoleUpdate)]
    public Task<IResult> SetPermissionsAsync(Guid roleId, SetRolePermissionsRequest request, CancellationToken cancellationToken) =>
        service.SetPermissionsAsync(roleId, User.ReadUserId(), request, cancellationToken).ToOkAsync();
}
