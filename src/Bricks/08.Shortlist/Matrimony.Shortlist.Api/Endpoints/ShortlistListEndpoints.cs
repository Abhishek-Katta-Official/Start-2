using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Shortlist.Api.Endpoints;

public static class ShortlistListEndpoints
{
    public static void MapShortlistListEndpoints(this RouteGroupBuilder group)
    {
        var lists = group.MapGroup("/lists").RequireAuthorization(AuthorizationPolicies.SignedIn);
        lists.MapGet("/", (ClaimsPrincipal user, IMemberShortlistService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
        lists.MapPost("/", (ShortlistListRequest request, ClaimsPrincipal user, IMemberShortlistService service, CancellationToken cancellationToken) =>
            service.CreateAsync(user.ReadUserId(), user.ReadUserId(), request, cancellationToken).ToOkAsync());
        lists.MapPut("/reorder", (ShortlistReorderRequest request, ClaimsPrincipal user, IMemberShortlistService service, CancellationToken cancellationToken) =>
            service.ReorderAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        lists.MapPut("/{shortlistId:guid}", (Guid shortlistId, ShortlistListRequest request, ClaimsPrincipal user, IMemberShortlistService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(user.ReadUserId(), shortlistId, request, cancellationToken).ToOkAsync());
        lists.MapShortlistLifecycleEndpoints();
    }

    private static void MapShortlistLifecycleEndpoints(this RouteGroupBuilder lists)
    {
        lists.MapPost("/{shortlistId:guid}/archive", (Guid shortlistId, ClaimsPrincipal user, IMemberShortlistService service, CancellationToken cancellationToken) =>
            service.ArchiveAsync(user.ReadUserId(), shortlistId, cancellationToken).ToOkAsync());
        lists.MapPost("/{shortlistId:guid}/restore", (Guid shortlistId, ClaimsPrincipal user, IMemberShortlistService service, CancellationToken cancellationToken) =>
            service.RestoreAsync(user.ReadUserId(), shortlistId, cancellationToken).ToOkAsync());
        lists.MapDelete("/{shortlistId:guid}", (Guid shortlistId, ClaimsPrincipal user, IMemberShortlistService service, CancellationToken cancellationToken) =>
            service.DeleteAsync(user.ReadUserId(), shortlistId, cancellationToken).ToNoContentAsync());
        lists.MapGet("/{shortlistId:guid}", (Guid shortlistId, ClaimsPrincipal user, IMemberShortlistService service, CancellationToken cancellationToken) =>
            service.FindAsync(user.ReadUserId(), shortlistId, cancellationToken).ToOkAsync());
        lists.MapShortlistItemEndpoints();
        lists.MapShortlistOrganizationEndpoints();
    }
}
