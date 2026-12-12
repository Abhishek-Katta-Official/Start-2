using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Tenant.BusinessLogicServices.Interfaces;
using Matrimony.Tenant.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Tenant.Api.Controllers;

[ApiController]
[Route("api/tenants")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Tenant")]
public sealed class TenantMembershipController(ITenantMembershipService service) : ControllerBase
{
    [HttpGet("{id:guid}/users")]
    public Task<IResult> ListUsersAsync(Guid id, CancellationToken cancellationToken) =>
        service.ListUsersAsync(User.ReadUserId(), id, cancellationToken).ToOkAsync();

    [HttpGet("{id:guid}/invitations")]
    public Task<IResult> ListInvitationsAsync(Guid id, CancellationToken cancellationToken) =>
        service.ListInvitationsAsync(User.ReadUserId(), id, cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/invitations")]
    public Task<IResult> InviteAsync(Guid id, InviteTenantUserRequest request, CancellationToken cancellationToken) =>
        service.InviteAsync(User.ReadUserId(), id, request, cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/invitations/{invitationId:guid}/resend")]
    public Task<IResult> ResendAsync(Guid id, Guid invitationId, CancellationToken cancellationToken) =>
        service.ResendAsync(User.ReadUserId(), id, invitationId, cancellationToken).ToOkAsync();

    [HttpPost("{id:guid}/invitations/{invitationId:guid}/revoke")]
    public Task<IResult> RevokeAsync(Guid id, Guid invitationId, CancellationToken cancellationToken) =>
        service.RevokeAsync(User.ReadUserId(), id, invitationId, cancellationToken).ToOkAsync();

    [HttpPost("invitations/accept")]
    public Task<IResult> AcceptAsync(AcceptTenantInvitationRequest request, CancellationToken cancellationToken) =>
        service.AcceptAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();
}
