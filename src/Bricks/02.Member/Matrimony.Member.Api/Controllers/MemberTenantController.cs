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
public sealed class MemberTenantController(IMemberTenantService service) : ControllerBase
{
    [HttpGet("tenants")]
    public Task<IResult> ListTenantsAsync(Guid memberId, CancellationToken cancellationToken) =>
        service.ListTenantsAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();

    [HttpPost("tenants")]
    public Task<IResult> AssociateAsync(Guid memberId, AssociateTenantRequest request, CancellationToken cancellationToken) =>
        service.AssociateAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpPost("tenants/{tenantMembershipId:guid}/transfer")]
    public Task<IResult> TransferTenantAsync(Guid memberId, Guid tenantMembershipId, TransferTenantRequest request, CancellationToken cancellationToken) =>
        service.TransferTenantAsync(User.ReadUserId(), memberId, tenantMembershipId, request, cancellationToken).ToOkAsync();

    [HttpGet("branches/history")]
    public Task<IResult> ListBranchHistoryAsync(Guid memberId, CancellationToken cancellationToken) =>
        service.ListBranchHistoryAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();

    [HttpPost("branches")]
    public Task<IResult> AssignBranchAsync(Guid memberId, AssignBranchRequest request, CancellationToken cancellationToken) =>
        service.AssignBranchAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpPost("branches/transfer")]
    public Task<IResult> TransferBranchAsync(Guid memberId, TransferBranchRequest request, CancellationToken cancellationToken) =>
        service.TransferBranchAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();
}
