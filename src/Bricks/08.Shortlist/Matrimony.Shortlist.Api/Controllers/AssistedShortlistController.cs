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
public sealed class AssistedShortlistController(IShortlistService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> ListAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        service.ListAsync(memberUserId, cancellationToken).ToOkAsync();

    [HttpPost]
    public Task<IResult> AddAsync(Guid memberUserId, ShortlistEntryRequest request, CancellationToken cancellationToken) =>
        service.AddAsync(memberUserId, User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpDelete("{candidateUserId:guid}")]
    public Task<IResult> RemoveAsync(Guid memberUserId, Guid candidateUserId, CancellationToken cancellationToken) =>
        service.RemoveAsync(memberUserId, User.ReadUserId(), candidateUserId, cancellationToken).ToOkAsync();
}
