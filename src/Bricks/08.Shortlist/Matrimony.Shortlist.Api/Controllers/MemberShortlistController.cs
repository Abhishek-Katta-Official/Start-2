using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Shortlist.Api.Controllers;

[ApiController]
[Route("api/shortlists")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Shortlist")]
public sealed class MemberShortlistController(IShortlistService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost]
    public Task<IResult> AddAsync(ShortlistEntryRequest request, CancellationToken cancellationToken) =>
        service.AddAsync(User.ReadUserId(), User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpDelete("{candidateUserId:guid}")]
    public Task<IResult> RemoveAsync(Guid candidateUserId, CancellationToken cancellationToken) =>
        service.RemoveAsync(User.ReadUserId(), User.ReadUserId(), candidateUserId, cancellationToken).ToOkAsync();
}
