using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Member.Api.Controllers;

[ApiController]
[Route("api/members/{memberId:guid}")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Member")]
public sealed class MemberUserController(IMemberUserService service) : ControllerBase
{
    [HttpGet("users")]
    public Task<IResult> ListAsync(Guid memberId, CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();

    [HttpPost("users")]
    public Task<IResult> LinkAsync(Guid memberId, LinkUserRequest request, CancellationToken cancellationToken) =>
        service.LinkAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpPatch("users/{linkId:guid}")]
    public Task<IResult> UpdateAsync(Guid memberId, Guid linkId, UpdateLinkRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(User.ReadUserId(), memberId, linkId, request, cancellationToken).ToOkAsync();

    [HttpDelete("users/{linkId:guid}")]
    public Task<IResult> RevokeAsync(Guid memberId, Guid linkId, string? reason, CancellationToken cancellationToken) =>
        service.RevokeAsync(User.ReadUserId(), memberId, linkId, reason, cancellationToken).ToOkAsync();

    [HttpPost("users/{linkId:guid}/resend-invitation")]
    public Task<IResult> ResendInvitationAsync(Guid memberId, Guid linkId, CancellationToken cancellationToken) =>
        service.ResendInvitationAsync(User.ReadUserId(), memberId, linkId, cancellationToken).ToOkAsync();

    [HttpGet("access-grants")]
    public Task<IResult> ListGrantsAsync(Guid memberId, CancellationToken cancellationToken) =>
        service.ListGrantsAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();

    [HttpPost("access-grants")]
    public Task<IResult> GrantAsync(Guid memberId, GrantAccessRequest request, CancellationToken cancellationToken) =>
        service.GrantAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpDelete("access-grants/{grantId:guid}")]
    public Task<IResult> RevokeGrantAsync(Guid memberId, Guid grantId, CancellationToken cancellationToken) =>
        service.RevokeGrantAsync(User.ReadUserId(), memberId, grantId, cancellationToken).ToOkAsync();
}
