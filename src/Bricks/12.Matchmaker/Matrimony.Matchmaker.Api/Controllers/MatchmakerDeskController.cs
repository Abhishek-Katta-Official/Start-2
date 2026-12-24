using Matrimony.Endpoints.Authorization;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matchmaker.Api.Controllers;

[ApiController]
[Route("api/matchmakers/desk/members")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Matchmaker desk")]
public sealed class MatchmakerDeskController(IMatchmakerDeskService service) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lists the caller's members, or every assisted member in the caller's scope.")]
    public Task<IReadOnlyList<DeskMemberResponse>> ListAsync(string? scope, CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), scope, cancellationToken);

    [HttpGet("{memberUserId:guid}")]
    [EndpointSummary("Opens one member for their matchmaker or a supervisor.")]
    public Task<DeskMemberDetailResponse> OpenAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        service.OpenAsync(ActFor(memberUserId), cancellationToken);

    [HttpPost("{memberUserId:guid}/permission")]
    [RequirePermission(MatchmakerPermissions.DelegationRecord)]
    [EndpointSummary("Records what the member allowed in person or by phone. The member is told.")]
    public Task<DeskMemberDetailResponse> RecordPermissionAsync(Guid memberUserId, RecordPermissionRequest request, CancellationToken cancellationToken) =>
        service.RecordPermissionAsync(ActFor(memberUserId), request, cancellationToken);

    [HttpPost("{memberUserId:guid}/permission/withdraw")]
    [EndpointSummary("Withdraws the permission for the member.")]
    public Task<DeskMemberDetailResponse> WithdrawPermissionAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        service.WithdrawPermissionAsync(ActFor(memberUserId), cancellationToken);

    [HttpPost("{memberUserId:guid}/proposals")]
    [RequirePermission(MatchmakerPermissions.ProposalCreate)]
    [EndpointSummary("Shows a match to the member. The other person is not told.")]
    public Task<DeskMemberDetailResponse> ProposeAsync(Guid memberUserId, ProposeCandidateRequest request, CancellationToken cancellationToken) =>
        service.ProposeAsync(ActFor(memberUserId), request, cancellationToken);

    [HttpPost("{memberUserId:guid}/proposals/{proposalId:guid}/withdraw")]
    [RequirePermission(MatchmakerPermissions.ProposalCreate)]
    [EndpointSummary("Takes back a proposed match the member has not answered.")]
    public Task<DeskMemberDetailResponse> WithdrawProposalAsync(Guid memberUserId, Guid proposalId, CancellationToken cancellationToken) =>
        service.WithdrawProposalAsync(ActFor(memberUserId), proposalId, cancellationToken);

    [HttpPost("{memberUserId:guid}/assignment")]
    [RequirePermission(MatchmakerPermissions.AssignmentManage)]
    [EndpointSummary("Gives the member another matchmaker, with a reason.")]
    public Task<DeskMemberDetailResponse> AssignAsync(Guid memberUserId, AssignMatchmakerRequest request, CancellationToken cancellationToken) =>
        service.AssignAsync(ActFor(memberUserId), request, cancellationToken);

    private MatchmakerServiceActor ActFor(Guid memberUserId) => new(User.ReadUserId(), memberUserId);
}
