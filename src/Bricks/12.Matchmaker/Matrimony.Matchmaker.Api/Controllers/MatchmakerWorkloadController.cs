using Matrimony.Endpoints.Authorization;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.DTOs.Requests;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.Matchmaker.Domain.Rules;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matchmaker.Api.Controllers;

[ApiController]
[Route("api/matchmakers/desk/workload")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Matchmaker desk")]
public sealed class MatchmakerWorkloadController(IMatchmakerWorkloadService service) : ControllerBase
{
    [HttpGet]
    [RequirePermission(MatchmakerPermissions.AssignmentView)]
    [EndpointSummary("Lists how many members each matchmaker in scope looks after.")]
    public Task<IReadOnlyList<MatchmakerWorkloadResponse>> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), cancellationToken);

    [HttpPut("{matchmakerId:guid}")]
    [RequirePermission(MatchmakerPermissions.CapacityManage)]
    [EndpointSummary("Changes how many members a matchmaker can look after.")]
    public Task<IReadOnlyList<MatchmakerWorkloadResponse>> ChangeCapacityAsync(Guid matchmakerId, ChangeCapacityRequest request, CancellationToken cancellationToken) =>
        service.ChangeCapacityAsync(User.ReadUserId(), matchmakerId, request, cancellationToken);
}
