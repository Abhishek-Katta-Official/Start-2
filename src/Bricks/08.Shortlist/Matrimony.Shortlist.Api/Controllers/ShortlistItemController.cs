using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Shortlist.Api.Controllers;

[ApiController]
[Route("api/shortlists/lists")]
[Authorize(Policy = AuthorizationPolicies.SignedIn)]
[Tags("Shortlist")]
public sealed class ShortlistItemController(IShortlistItemService service) : ControllerBase
{
    [HttpGet("{shortlistId:guid}/items")]
    public Task<IResult> ListAsync(Guid shortlistId, [FromQuery] ShortlistItemQuery query, CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), shortlistId, query, cancellationToken).ToOkAsync();

    [HttpPost("{shortlistId:guid}/items")]
    public Task<IResult> AddAsync(Guid shortlistId, ShortlistItemRequest request, CancellationToken cancellationToken) =>
        service.AddAsync(User.ReadUserId(), User.ReadUserId(), shortlistId, request, cancellationToken).ToOkAsync();

    [HttpPut("{shortlistId:guid}/items/reorder")]
    public Task<IResult> ReorderAsync(Guid shortlistId, ShortlistReorderRequest request, CancellationToken cancellationToken) =>
        service.ReorderAsync(User.ReadUserId(), shortlistId, request, cancellationToken).ToOkAsync();

    [HttpGet("items/{itemId:guid}")]
    public Task<IResult> FindAsync(Guid itemId, CancellationToken cancellationToken) =>
        service.FindAsync(User.ReadUserId(), itemId, cancellationToken).ToOkAsync();

    [HttpPut("items/{itemId:guid}")]
    public Task<IResult> UpdateAsync(Guid itemId, ShortlistItemUpdateRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(User.ReadUserId(), User.ReadUserId(), itemId, request, cancellationToken).ToOkAsync();

    [HttpDelete("items/{itemId:guid}")]
    public Task<IResult> RemoveAsync(Guid itemId, CancellationToken cancellationToken) =>
        service.RemoveAsync(User.ReadUserId(), User.ReadUserId(), itemId, cancellationToken).ToNoContentAsync();

    [HttpGet("items/{itemId:guid}/activity")]
    public Task<IResult> ListActivityAsync(Guid itemId, CancellationToken cancellationToken) =>
        service.ListActivityAsync(User.ReadUserId(), itemId, cancellationToken).ToOkAsync();
}
