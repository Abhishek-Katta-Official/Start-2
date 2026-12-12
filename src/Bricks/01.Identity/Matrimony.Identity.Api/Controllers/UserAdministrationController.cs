using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Identity.Api.Controllers;

[ApiController]
[Route("api/identity")]
[Tags("Identity")]
public sealed class UserAdministrationController(IUserAccountService userAccountService, IUserAdministrationService userAdministrationService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        userAccountService.ListAsync(cancellationToken).ToOkAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        userAccountService.CalculateStatisticsAsync(cancellationToken).ToOkAsync();

    [HttpGet("users")]
    [RequirePermission(PermissionCodes.UserView)]
    public Task<IResult> SearchAsync([FromQuery] UserSearchRequest request, CancellationToken cancellationToken) =>
        userAdministrationService.SearchAsync(request, cancellationToken).ToOkAsync();

    [HttpPost("users")]
    [RequirePermission("MEMBER.RECORD.REGISTER")]
    public Task<IResult> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken) =>
        userAccountService.RegisterAsync(request, cancellationToken).ToOkAsync();

    [HttpGet("users/{userId:guid}")]
    [RequirePermission(PermissionCodes.UserView)]
    public Task<IResult> FindAsync(Guid userId, CancellationToken cancellationToken) =>
        userAdministrationService.FindAsync(userId, cancellationToken).ToOkOrNotFoundAsync();

    [HttpPost("users/{userId:guid}/suspend")]
    [RequirePermission(PermissionCodes.UserSuspend)]
    public Task<IResult> ApplyAsync(Guid userId, AccountActionRequest request, CancellationToken cancellationToken) =>
        userAdministrationService.ApplyAsync(userId, User.ReadUserId(), AccountAction.Suspend, request, cancellationToken).ToOkAsync();

    [HttpPost("users/{userId:guid}/reactivate")]
    [RequirePermission(PermissionCodes.UserReactivate)]
    public Task<IResult> ApplyUsersReactivateAsync(Guid userId, AccountActionRequest request, CancellationToken cancellationToken) =>
        userAdministrationService.ApplyAsync(userId, User.ReadUserId(), AccountAction.Reactivate, request, cancellationToken).ToOkAsync();

    [HttpPost("users/{userId:guid}/unlock")]
    [RequirePermission(PermissionCodes.UserUnlock)]
    public Task<IResult> ApplyUsersUnlockAsync(Guid userId, AccountActionRequest request, CancellationToken cancellationToken) =>
        userAdministrationService.ApplyAsync(userId, User.ReadUserId(), AccountAction.Unlock, request, cancellationToken).ToOkAsync();

    [HttpPost("users/{userId:guid}/deactivate")]
    [RequirePermission(PermissionCodes.UserDeactivate)]
    public Task<IResult> ApplyUsersDeactivateAsync(Guid userId, AccountActionRequest request, CancellationToken cancellationToken) =>
        userAdministrationService.ApplyAsync(userId, User.ReadUserId(), AccountAction.Deactivate, request, cancellationToken).ToOkAsync();

    [HttpDelete("users/{userId:guid}/sessions/{sessionId:guid}")]
    [RequirePermission(PermissionCodes.SessionRevokeAny)]
    public Task<IResult> RevokeSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken) =>
        userAdministrationService.RevokeSessionAsync(userId, sessionId, cancellationToken).ToOkAsync();

    [HttpDelete("users/{userId:guid}/sessions")]
    [RequirePermission(PermissionCodes.SessionRevokeAny)]
    public Task<IResult> RevokeAllSessionsAsync(Guid userId, CancellationToken cancellationToken) =>
        userAdministrationService.RevokeAllSessionsAsync(userId, cancellationToken).ToOkAsync();
}
