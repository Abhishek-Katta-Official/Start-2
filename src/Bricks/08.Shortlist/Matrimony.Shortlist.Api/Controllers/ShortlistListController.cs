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
public sealed class ShortlistListController(IMemberShortlistService service) : ControllerBase
{
    [HttpGet]
    public Task<IResult> ListAsync(CancellationToken cancellationToken) =>
        service.ListAsync(User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost]
    public Task<IResult> CreateAsync(ShortlistListRequest request, CancellationToken cancellationToken) =>
        service.CreateAsync(User.ReadUserId(), User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPut("reorder")]
    public Task<IResult> ReorderAsync(ShortlistReorderRequest request, CancellationToken cancellationToken) =>
        service.ReorderAsync(User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpPut("{shortlistId:guid}")]
    public Task<IResult> UpdateAsync(Guid shortlistId, ShortlistListRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(User.ReadUserId(), shortlistId, request, cancellationToken).ToOkAsync();

    [HttpPost("{shortlistId:guid}/archive")]
    public Task<IResult> ArchiveAsync(Guid shortlistId, CancellationToken cancellationToken) =>
        service.ArchiveAsync(User.ReadUserId(), shortlistId, cancellationToken).ToOkAsync();

    [HttpPost("{shortlistId:guid}/restore")]
    public Task<IResult> RestoreAsync(Guid shortlistId, CancellationToken cancellationToken) =>
        service.RestoreAsync(User.ReadUserId(), shortlistId, cancellationToken).ToOkAsync();

    [HttpDelete("{shortlistId:guid}")]
    public Task<IResult> DeleteAsync(Guid shortlistId, CancellationToken cancellationToken) =>
        service.DeleteAsync(User.ReadUserId(), shortlistId, cancellationToken).ToNoContentAsync();

    [HttpGet("{shortlistId:guid}")]
    public Task<IResult> FindAsync(Guid shortlistId, CancellationToken cancellationToken) =>
        service.FindAsync(User.ReadUserId(), shortlistId, cancellationToken).ToOkAsync();
}
