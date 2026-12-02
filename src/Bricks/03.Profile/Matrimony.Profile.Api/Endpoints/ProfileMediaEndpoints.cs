using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileMediaEndpoints
{
    public static void MapMediaEndpoints(this RouteGroupBuilder group)
    {
        var photos = group.MapGroup("/photos");
        photos.MapGet("/{mediaId:guid}/content", (Guid mediaId, ClaimsPrincipal user, IProfileMediaService service, CancellationToken cancellationToken) => service.OpenAsync(mediaId, user.ReadUserId(), cancellationToken).ToFileAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        photos.MapGet("/review-queue", (IProfileMediaService service, CancellationToken cancellationToken) => service.ListReviewQueueAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(ProfilePermissions.MediaModerate));
        photos.MapPost("/{mediaId:guid}/approve", (Guid mediaId, ClaimsPrincipal user, IProfileMediaService service, CancellationToken cancellationToken) => service.ApproveAsync(mediaId, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(ProfilePermissions.MediaModerate));
        photos.MapPost("/{mediaId:guid}/reject", (Guid mediaId, RejectProfileRequest request, ClaimsPrincipal user, IProfileMediaService service, CancellationToken cancellationToken) => service.RejectAsync(mediaId, user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(ProfilePermissions.MediaModerate));
        group.MapGroup("/documents").MapDocumentModerationEndpoints();
    }

    private static void MapDocumentModerationEndpoints(this RouteGroupBuilder documents)
    {
        documents.MapGet("/{documentId:guid}/content", (Guid documentId, ClaimsPrincipal user, IProfileDocumentService service, CancellationToken cancellationToken) => service.OpenAsync(documentId, user.ReadUserId(), cancellationToken).ToFileAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        documents.MapGet("/review-queue", (IProfileDocumentService service, CancellationToken cancellationToken) => service.ListReviewQueueAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(ProfilePermissions.DocumentModerate));
        documents.MapPost("/{documentId:guid}/approve", (Guid documentId, ClaimsPrincipal user, IProfileDocumentService service, CancellationToken cancellationToken) => service.ApproveAsync(documentId, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(ProfilePermissions.DocumentModerate));
        documents.MapPost("/{documentId:guid}/reject", (Guid documentId, RejectProfileRequest request, ClaimsPrincipal user, IProfileDocumentService service, CancellationToken cancellationToken) => service.RejectAsync(documentId, user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(ProfilePermissions.DocumentModerate));
    }
}
