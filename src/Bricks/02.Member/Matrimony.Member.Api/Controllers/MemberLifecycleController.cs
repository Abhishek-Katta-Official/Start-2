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
public sealed class MemberLifecycleController(IMemberLifecycleService memberLifecycleService, IMemberClosureService memberClosureService) : ControllerBase
{
    [HttpPost("{memberId:guid}/activate")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ApplyAsync(Guid memberId, LifecycleRequest request, CancellationToken cancellationToken) =>
        memberLifecycleService.ApplyAsync(User.ReadUserId(), memberId, "activate", request, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/suspend")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ApplyMembersSuspendAsync(Guid memberId, LifecycleRequest request, CancellationToken cancellationToken) =>
        memberLifecycleService.ApplyAsync(User.ReadUserId(), memberId, "suspend", request, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/reactivate")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ApplyMembersReactivateAsync(Guid memberId, LifecycleRequest request, CancellationToken cancellationToken) =>
        memberLifecycleService.ApplyAsync(User.ReadUserId(), memberId, "reactivate", request, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/inactivate")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ApplyMembersInactivateAsync(Guid memberId, LifecycleRequest request, CancellationToken cancellationToken) =>
        memberLifecycleService.ApplyAsync(User.ReadUserId(), memberId, "inactivate", request, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/mark-incomplete")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ApplyMembersMarkIncompleteAsync(Guid memberId, LifecycleRequest request, CancellationToken cancellationToken) =>
        memberLifecycleService.ApplyAsync(User.ReadUserId(), memberId, "mark-incomplete", request, cancellationToken).ToOkAsync();

    [HttpPost("{memberId:guid}/close")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> CloseAsync(Guid memberId, LifecycleRequest request, CancellationToken cancellationToken) =>
        memberClosureService.CloseAsync(User.ReadUserId(), memberId, request, cancellationToken).ToOkAsync();

    [HttpGet("{memberId:guid}/status-history")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ListStatusHistoryAsync(Guid memberId, CancellationToken cancellationToken) =>
        memberLifecycleService.ListStatusHistoryAsync(User.ReadUserId(), memberId, cancellationToken).ToOkAsync();

    [HttpGet("deletion-requests")]
    [RequirePermission("MEMBER.DELETE.REVIEW")]
    public Task<IResult> ListOpenAsync(CancellationToken cancellationToken) =>
        memberClosureService.ListOpenAsync(User.ReadUserId(), cancellationToken).ToOkAsync();
}
