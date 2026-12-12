using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.PrivacySafety.BusinessLogicServices.Interfaces;
using Matrimony.PrivacySafety.DTOs.Requests;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.PrivacySafety.Api.Controllers;

[ApiController]
[Route("api/privacy-safety")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("PrivacySafety")]
public sealed class MemberBlockController(IMemberBlockService service) : ControllerBase
{
    [HttpGet("blocks")]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("blocks")]
    public Task<IResult> BlockAsync(BlockMemberRequest request, CancellationToken cancellationToken) =>
        service.BlockAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpDelete("blocks/{blockedUserId:guid}")]
    public async Task<IResult> UnblockAsync(Guid blockedUserId, CancellationToken cancellationToken) =>
        await service.UnblockAsync(User.ReadUserId(), blockedUserId, cancellationToken) ? Results.NoContent() : Results.NotFound();

    [HttpPost("admin/blocks/revoke")]
    [RequirePermission(PrivacySafetyPermissions.BlockRevoke)]
    public async Task<IResult> RevokeAsStaffAsync(RevokeBlockRequest request, CancellationToken cancellationToken) =>
        await service.RevokeAsStaffAsync(User.ReadUserId(), request, cancellationToken) ? Results.NoContent() : Results.NotFound();
}
