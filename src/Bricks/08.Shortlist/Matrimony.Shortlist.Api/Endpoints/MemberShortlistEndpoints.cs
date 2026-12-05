using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Shortlist.Api.Endpoints;

public static class MemberShortlistEndpoints
{
    public static void MapMemberShortlistEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", (ClaimsPrincipal user, IShortlistService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/", (ShortlistEntryRequest request, ClaimsPrincipal user, IShortlistService service, CancellationToken cancellationToken) =>
            service.AddAsync(user.ReadUserId(), user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapDelete("/{candidateUserId:guid}", (Guid candidateUserId, ClaimsPrincipal user, IShortlistService service, CancellationToken cancellationToken) =>
            service.RemoveAsync(user.ReadUserId(), user.ReadUserId(), candidateUserId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
    }
}
