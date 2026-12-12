using Matrimony.Endpoints;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matching.Api.Controllers;

[ApiController]
[Route("api/matching")]
[Tags("Matching")]
public sealed class RecommendationController(IMatchRecommendationService matchRecommendationService, IMatchRecalculationService matchRecalculationService) : ControllerBase
{
    [HttpGet("recommendations")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> ListTodayAsync(CancellationToken cancellationToken) =>
        matchRecommendationService.ListTodayAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("recommendations/{candidateUserId:guid}/dismiss")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> DismissAsync(Guid candidateUserId, CancellationToken cancellationToken) =>
        matchRecommendationService.DismissAsync(User.ReadUserId(), candidateUserId, cancellationToken).ToOkAsync();

    [HttpGet("members/{memberUserId:guid}/recommendations")]
    [Authorize(Policy = AuthorizationPolicies.Staff)]
    public Task<IResult> ListTodayMembersRecommendationsAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        matchRecommendationService.ListTodayAsync(memberUserId, cancellationToken).ToOkAsync();

    [HttpPost("recalculate")]
    [Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
    public Task<IResult> RecalculateAllAsync(CancellationToken cancellationToken) =>
        matchRecalculationService.RecalculateAllAsync(cancellationToken).ToOkAsync();
}
