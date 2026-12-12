using Matrimony.Endpoints;
using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Matching.Api.Controllers;

[ApiController]
[Route("api/matching/overrides")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Matching")]
public sealed class OverrideController(IMatchOverrideService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        service.ListForMemberAsync(memberUserId, cancellationToken).ToOkAsync();

    [HttpPost]
    public Task<IResult> AddAsync(MatchOverrideRequest request, CancellationToken cancellationToken) =>
        service.AddAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpDelete("{id:guid}")]
    public Task<IResult> RemoveAsync(Guid id, CancellationToken cancellationToken) =>
        service.RemoveAsync(id, cancellationToken).ToNoContentAsync();
}
