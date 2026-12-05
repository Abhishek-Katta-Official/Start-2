using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Shortlist.Api.Endpoints;

public static class AssistedShortlistEndpoints
{
    public static void MapAssistedShortlistEndpoints(this RouteGroupBuilder group)
    {
        var assisted = group.MapGroup("/members/{memberUserId:guid}").RequireAuthorization(AuthorizationPolicies.Staff);
        assisted.MapGet("/", (Guid memberUserId, IShortlistService service, CancellationToken cancellationToken) =>
            service.ListAsync(memberUserId, cancellationToken).ToOkAsync());
        assisted.MapPost("/", (Guid memberUserId, ShortlistEntryRequest request, ClaimsPrincipal user, IShortlistService service, CancellationToken cancellationToken) =>
            service.AddAsync(memberUserId, user.ReadUserId(), request, cancellationToken).ToOkAsync());
        assisted.MapDelete("/{candidateUserId:guid}", (Guid memberUserId, Guid candidateUserId, ClaimsPrincipal user, IShortlistService service, CancellationToken cancellationToken) =>
            service.RemoveAsync(memberUserId, user.ReadUserId(), candidateUserId, cancellationToken).ToOkAsync());
    }
}
