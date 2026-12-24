using Matrimony.Endpoints.Controllers;
using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.DTOs.Responses;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matchmaker.Api.Controllers;

[ApiController]
[Route("api/matchmakers")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Matchmaker")]
public sealed class MatchmakerController(IMatchmakerStaffService service) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Lists the matchmakers a member can choose, and whether they have room.")]
    public Task<IReadOnlyList<MatchmakerListingResponse>> ListActiveAsync(Guid? branchId, CancellationToken cancellationToken) =>
        service.ListActiveAsync(branchId, cancellationToken);

    [HttpGet("records")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    [EndpointSummary("Lists the matchmaker records of the caller's bureau, with their user ids.")]
    public Task<IReadOnlyList<MatchmakerStaffResponse>> ListRecordsAsync(CancellationToken cancellationToken) =>
        service.ListRecordsAsync(cancellationToken);

    [HttpGet("me")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    [EndpointSummary("Reads the caller's own matchmaker record.")]
    public Task<ActionResult<MatchmakerStaffResponse>> FindByUserAsync(CancellationToken cancellationToken) =>
        service.FindByUserAsync(User.ReadUserId(), cancellationToken).ToOkOrNotFoundResultAsync();

    [HttpGet("{id:guid}")]
    [EndpointSummary("Reads one matchmaker.")]
    public Task<ActionResult<MatchmakerListingResponse>> FindAsync(Guid id, CancellationToken cancellationToken) =>
        service.FindAsync(id, cancellationToken).ToOkOrNotFoundResultAsync();

    [HttpGet("statistics")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    [EndpointSummary("Counts matchmakers by status.")]
    public Task<MatchmakerStaffStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken) =>
        service.CalculateStatisticsAsync(cancellationToken);
}
