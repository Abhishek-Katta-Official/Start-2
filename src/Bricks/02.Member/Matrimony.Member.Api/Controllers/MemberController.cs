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
public sealed class MemberController(IMemberAccountService service) : ControllerBase
{
    [HttpGet("me")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> FindMineAsync(CancellationToken cancellationToken) =>
        service.FindMineAsync(User.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync();

    [HttpPut("me")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> StartAsync(StartMemberRequest request, CancellationToken cancellationToken) =>
        service.StartAsync(User.ReadUserId(), User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPut("me/path")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ChoosePathAsync(ChoosePathRequest request, CancellationToken cancellationToken) =>
        service.ChoosePathAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPut("me/bureau")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> AssignBureauAsync(AssignBureauRequest request, CancellationToken cancellationToken) =>
        service.AssignBureauAsync(User.ReadUserId(), User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpGet("me/memberships")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ListMyMembershipsAsync(CancellationToken cancellationToken) =>
        service.ListMyMembershipsAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("assigned")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> ListAssignedAsync(Guid matchmakerId, CancellationToken cancellationToken) =>
        service.ListAssignedAsync(matchmakerId, cancellationToken).ToOkAsync();

    [HttpGet]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken).ToOkAsync();

    [HttpGet("options")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public IResult ReadOptions() =>
        Results.Ok(service.ReadOptions());

    [HttpGet("search")]
    [RequirePermission("MEMBER.VIEW")]
    public Task<IResult> SearchAsync([FromQuery] MemberSearchRequest request, CancellationToken cancellationToken) =>
        service.SearchAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();
}
