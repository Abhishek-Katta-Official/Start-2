using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Shortlist.Api.Endpoints;

public static class ShortlistItemEndpoints
{
    public static void MapShortlistItemEndpoints(this RouteGroupBuilder lists)
    {
        lists.MapGet("/{shortlistId:guid}/items", (Guid shortlistId, [AsParameters] ShortlistItemQuery query, ClaimsPrincipal user, IShortlistItemService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), shortlistId, query, cancellationToken).ToOkAsync());
        lists.MapPost("/{shortlistId:guid}/items", (Guid shortlistId, ShortlistItemRequest request, ClaimsPrincipal user, IShortlistItemService service, CancellationToken cancellationToken) =>
            service.AddAsync(user.ReadUserId(), user.ReadUserId(), shortlistId, request, cancellationToken).ToOkAsync());
        lists.MapPut("/{shortlistId:guid}/items/reorder", (Guid shortlistId, ShortlistReorderRequest request, ClaimsPrincipal user, IShortlistItemService service, CancellationToken cancellationToken) =>
            service.ReorderAsync(user.ReadUserId(), shortlistId, request, cancellationToken).ToOkAsync());
        lists.MapSingleItemEndpoints();
    }

    private static void MapSingleItemEndpoints(this RouteGroupBuilder lists)
    {
        lists.MapGet("/items/{itemId:guid}", (Guid itemId, ClaimsPrincipal user, IShortlistItemService service, CancellationToken cancellationToken) =>
            service.FindAsync(user.ReadUserId(), itemId, cancellationToken).ToOkAsync());
        lists.MapPut("/items/{itemId:guid}", (Guid itemId, ShortlistItemUpdateRequest request, ClaimsPrincipal user, IShortlistItemService service, CancellationToken cancellationToken) =>
            service.UpdateAsync(user.ReadUserId(), user.ReadUserId(), itemId, request, cancellationToken).ToOkAsync());
        lists.MapDelete("/items/{itemId:guid}", (Guid itemId, ClaimsPrincipal user, IShortlistItemService service, CancellationToken cancellationToken) =>
            service.RemoveAsync(user.ReadUserId(), user.ReadUserId(), itemId, cancellationToken).ToNoContentAsync());
        lists.MapGet("/items/{itemId:guid}/activity", (Guid itemId, ClaimsPrincipal user, IShortlistItemService service, CancellationToken cancellationToken) =>
            service.ListActivityAsync(user.ReadUserId(), itemId, cancellationToken).ToOkAsync());
    }
}
