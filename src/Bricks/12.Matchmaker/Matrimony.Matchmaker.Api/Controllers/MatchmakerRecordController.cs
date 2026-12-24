using Matrimony.Endpoints.Authorization;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matchmaker.Api.Controllers;

[ApiController]
[Route("api/matchmakers/desk/records")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Matchmaker desk")]
public sealed class MatchmakerRecordController(IMatchmakerRecordService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(MatchmakerPermissions.AssignmentView)]
    [EndpointSummary("Lists the matchmakers in scope with their status, caseload and available actions.")]
    public Task<IReadOnlyList<MatchmakerRecordResponse>> ListAsync(Guid? branchId, CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), branchId, cancellationToken);

    [HttpGet("{matchmakerId:guid}/history")]
    [RequirePermission(MatchmakerPermissions.AssignmentView)]
    [EndpointSummary("Lists who changed a matchmaker record, and why.")]
    public Task<IReadOnlyList<MatchmakerRecordHistoryResponse>> ListHistoryAsync(Guid matchmakerId, CancellationToken cancellationToken) =>
        service.ListHistoryAsync(User.ReadUserId(), matchmakerId, cancellationToken);

    [HttpPost]
    [RequirePermission(MatchmakerPermissions.RecordManage)]
    [EndpointSummary("Adds a matchmaker to a branch.")]
    public Task<IReadOnlyList<MatchmakerRecordResponse>> CreateAsync(CreateMatchmakerRequest request, CancellationToken cancellationToken) =>
        service.CreateAsync(User.ReadUserId(), request, cancellationToken);

    [HttpPut("{matchmakerId:guid}")]
    [RequirePermission(MatchmakerPermissions.RecordManage)]
    [EndpointSummary("Changes what members see about a matchmaker.")]
    public Task<IReadOnlyList<MatchmakerRecordResponse>> UpdateAsync(Guid matchmakerId, UpdateMatchmakerRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(User.ReadUserId(), matchmakerId, request, cancellationToken);

    [HttpPost("{matchmakerId:guid}/pause")]
    [RequirePermission(MatchmakerPermissions.RecordManage)]
    [EndpointSummary("Stops a matchmaker from getting new members. Current members stay.")]
    public Task<IReadOnlyList<MatchmakerRecordResponse>> PauseAsync(Guid matchmakerId, ChangeMatchmakerStatusRequest request, CancellationToken cancellationToken) =>
        service.ChangeStatusAsync(User.ReadUserId(), matchmakerId, MatchmakerAction.Pause, request, cancellationToken);

    [HttpPost("{matchmakerId:guid}/resume")]
    [RequirePermission(MatchmakerPermissions.RecordManage)]
    [EndpointSummary("Lets a matchmaker take new members again.")]
    public Task<IReadOnlyList<MatchmakerRecordResponse>> ResumeAsync(Guid matchmakerId, ChangeMatchmakerStatusRequest request, CancellationToken cancellationToken) =>
        service.ChangeStatusAsync(User.ReadUserId(), matchmakerId, MatchmakerAction.Resume, request, cancellationToken);

    [HttpPost("{matchmakerId:guid}/archive")]
    [RequirePermission(MatchmakerPermissions.RecordManage)]
    [EndpointSummary("Archives a matchmaker who looks after no members.")]
    public Task<IReadOnlyList<MatchmakerRecordResponse>> ArchiveAsync(Guid matchmakerId, ChangeMatchmakerStatusRequest request, CancellationToken cancellationToken) =>
        service.ChangeStatusAsync(User.ReadUserId(), matchmakerId, MatchmakerAction.Archive, request, cancellationToken);
}
