using Matrimony.Endpoints.Authorization;
using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Profile.Api.Controllers;

[ApiController]
[Route("api/profiles")]
[Tags("Profile")]
public sealed class ProfileMediaController(IProfileMediaService profileMediaService, IProfileDocumentService profileDocumentService) : ControllerBase
{
    [HttpGet("photos/{mediaId:guid}/content")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> OpenAsync(Guid mediaId, CancellationToken cancellationToken) =>
        profileMediaService.OpenAsync(mediaId, User.ReadUserId(), cancellationToken).ToFileAsync();

    [HttpGet("photos/review-queue")]
    [RequirePermission(ProfilePermissions.MediaModerate)]
    public Task<IResult> ListReviewQueueAsync(CancellationToken cancellationToken) =>
        profileMediaService.ListReviewQueueAsync(cancellationToken).ToOkAsync();

    [HttpPost("photos/{mediaId:guid}/approve")]
    [RequirePermission(ProfilePermissions.MediaModerate)]
    public Task<IResult> ApproveAsync(Guid mediaId, CancellationToken cancellationToken) =>
        profileMediaService.ApproveAsync(mediaId, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("photos/{mediaId:guid}/reject")]
    [RequirePermission(ProfilePermissions.MediaModerate)]
    public Task<IResult> RejectAsync(Guid mediaId, RejectProfileRequest request, CancellationToken cancellationToken) =>
        profileMediaService.RejectAsync(mediaId, User.ReadUserId(), request, cancellationToken).ToOkAsync();

    [HttpGet("documents/{documentId:guid}/content")]
    [Authorize(Policy = AuthorizationPolicies.SignedIn)]
    public Task<IResult> OpenDocumentsContentAsync(Guid documentId, CancellationToken cancellationToken) =>
        profileDocumentService.OpenAsync(documentId, User.ReadUserId(), cancellationToken).ToFileAsync();

    [HttpGet("documents/review-queue")]
    [RequirePermission(ProfilePermissions.DocumentModerate)]
    public Task<IResult> ListReviewQueueDocumentsReviewQueueAsync(CancellationToken cancellationToken) =>
        profileDocumentService.ListReviewQueueAsync(cancellationToken).ToOkAsync();

    [HttpPost("documents/{documentId:guid}/approve")]
    [RequirePermission(ProfilePermissions.DocumentModerate)]
    public Task<IResult> ApproveDocumentsApproveAsync(Guid documentId, CancellationToken cancellationToken) =>
        profileDocumentService.ApproveAsync(documentId, User.ReadUserId(), cancellationToken).ToOkAsync();

    [HttpPost("documents/{documentId:guid}/reject")]
    [RequirePermission(ProfilePermissions.DocumentModerate)]
    public Task<IResult> RejectDocumentsRejectAsync(Guid documentId, RejectProfileRequest request, CancellationToken cancellationToken) =>
        profileDocumentService.RejectAsync(documentId, User.ReadUserId(), request, cancellationToken).ToOkAsync();
}
