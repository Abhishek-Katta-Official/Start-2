using Matrimony.Endpoints;
using Matrimony.Profile.Api.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileWorkspaceMediaEndpoints
{
    public static void MapWorkspaceMediaEndpoints(this RouteGroupBuilder group, ProfileTarget target)
    {
        group.MapGet("/photos", (HttpContext http, IProfileMediaService service, CancellationToken cancellationToken) => service.ListAsync(target.MemberUserId(http), cancellationToken).ToOkAsync());
        group.MapPost("/photos", (HttpContext http, IFormFile file, [FromForm] string? kind, IProfileMediaService service, CancellationToken cancellationToken) => service.UploadAsync(target.Read(http), file.ToUpload(kind), cancellationToken).ToOkAsync()).DisableAntiforgery();
        group.MapPut("/photos/{mediaId:guid}/visibility", (HttpContext http, Guid mediaId, MediaVisibilityRequest request, IProfileMediaService service, CancellationToken cancellationToken) => service.ChangeVisibilityAsync(target.Read(http), mediaId, request, cancellationToken).ToOkAsync());
        group.MapPost("/photos/{mediaId:guid}/primary", (HttpContext http, Guid mediaId, IProfileMediaService service, CancellationToken cancellationToken) => service.SetPrimaryAsync(target.Read(http), mediaId, cancellationToken).ToOkAsync());
        group.MapPhotoArrangementEndpoints(target);
        group.MapDocumentEndpoints(target);
    }

    private static void MapPhotoArrangementEndpoints(this RouteGroupBuilder group, ProfileTarget target)
    {
        group.MapPost("/photos/reorder", (HttpContext http, ReorderPhotosRequest request, IProfileMediaService service, CancellationToken cancellationToken) => service.ReorderAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        group.MapDelete("/photos/{mediaId:guid}", (HttpContext http, Guid mediaId, IProfileMediaService service, CancellationToken cancellationToken) => service.DeleteAsync(target.Read(http), mediaId, cancellationToken).ToOkAsync());
    }

    private static void MapDocumentEndpoints(this RouteGroupBuilder group, ProfileTarget target)
    {
        group.MapGet("/documents", (HttpContext http, IProfileDocumentService service, CancellationToken cancellationToken) => service.ListAsync(target.MemberUserId(http), cancellationToken).ToOkAsync());
        group.MapPost("/documents", (HttpContext http, IFormFile file, [FromForm] string? kind, IProfileDocumentService service, CancellationToken cancellationToken) => service.UploadAsync(target.Read(http), file.ToUpload(kind), cancellationToken).ToOkAsync()).DisableAntiforgery();
        group.MapDelete("/documents/{documentId:guid}", (HttpContext http, Guid documentId, IProfileDocumentService service, CancellationToken cancellationToken) => service.DeleteAsync(target.Read(http), documentId, cancellationToken).ToOkAsync());
    }
}
