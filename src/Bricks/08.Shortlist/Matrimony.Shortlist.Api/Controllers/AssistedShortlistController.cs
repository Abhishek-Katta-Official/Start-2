using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Shortlist.Api.Controllers;

[ApiController]
[Route("api/shortlists/members/{memberUserId:guid}")]
[Authorize(Policy = AuthorizationPolicies.Staff)]
[Tags("Shortlist")]
public sealed class AssistedShortlistController(IAssistedShortlistService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> ListAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), memberUserId, cancellationToken).ToOkAsync();

    [HttpPost]
    public Task<IResult> AddAsync(Guid memberUserId, ShortlistEntryRequest request, CancellationToken cancellationToken) =>
        service.AddAsync(User.ReadUserId(), memberUserId, request, cancellationToken).ToOkAsync();

    [HttpDelete("{candidateUserId:guid}")]
    public Task<IResult> RemoveAsync(Guid memberUserId, Guid candidateUserId, CancellationToken cancellationToken) =>
        service.RemoveAsync(User.ReadUserId(), memberUserId, candidateUserId, cancellationToken).ToOkAsync();
}
