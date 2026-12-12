using Matrimony.Endpoints;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

public abstract class PhotoRequestWorkspaceControllerBase(IPhotoAccessRequestService photoAccessRequestService) : ControllerBase
{
    protected abstract Func<HttpContext, PhotoRequestActor> Target { get; }

    [HttpGet]
    [EndpointSummary("Lists photo requests received (Incoming, the default) or sent (Outgoing), optionally by status.")]
    public Task<IResult> ListAsync([FromQuery] string? direction, [FromQuery] string? status, CancellationToken cancellationToken) =>
        photoAccessRequestService.ListAsync(Target(HttpContext), direction, status, cancellationToken).ToOkAsync();

    [HttpPost]
    [EndpointSummary("Asks to see another profile's photos that are shared on request, for this member.")]
    public Task<IResult> RequestAsync(CreatePhotoRequestRequest request, CancellationToken cancellationToken) =>
        photoAccessRequestService.RequestAsync(Target(HttpContext), request.ProfileId, cancellationToken).ToOkAsync();

    [HttpPost("{requestId:guid}/approve")]
    [EndpointSummary("Approves a pending photo request: the requester sees the photos shared on request.")]
    public Task<IResult> ApproveAsync(Guid requestId, CancellationToken cancellationToken) =>
        photoAccessRequestService.ApproveAsync(Target(HttpContext), requestId, cancellationToken).ToOkAsync();

    [HttpPost("{requestId:guid}/decline")]
    [EndpointSummary("Declines a pending photo request.")]
    public Task<IResult> DeclineAsync(Guid requestId, CancellationToken cancellationToken) =>
        photoAccessRequestService.DeclineAsync(Target(HttpContext), requestId, cancellationToken).ToOkAsync();

    [HttpPost("{requestId:guid}/revoke")]
    [EndpointSummary("Revokes an approved photo request: the photos are hidden from the requester again.")]
    public Task<IResult> RevokeAsync(Guid requestId, CancellationToken cancellationToken) =>
        photoAccessRequestService.RevokeAsync(Target(HttpContext), requestId, cancellationToken).ToOkAsync();

    [HttpPost("{requestId:guid}/withdraw")]
    [EndpointSummary("Withdraws a pending photo request this member sent.")]
    public Task<IResult> WithdrawAsync(Guid requestId, CancellationToken cancellationToken) =>
        photoAccessRequestService.WithdrawAsync(Target(HttpContext), requestId, cancellationToken).ToOkAsync();
}
