using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Interest.Api.Endpoints;

public static class MemberInterestEndpoints
{
    public static void MapMemberInterestEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", (ClaimsPrincipal user, IInterestService service, CancellationToken cancellationToken) =>
            service.ListInboxAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/", (SendInterestRequest request, ClaimsPrincipal user, IInterestService service, CancellationToken cancellationToken) =>
            service.SendAsync(user.ReadUserId(), user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/{id:guid}/accept", (Guid id, ClaimsPrincipal user, IInterestService service, CancellationToken cancellationToken) =>
            service.AcceptAsync(user.ReadUserId(), user.ReadUserId(), id, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/{id:guid}/decline", (Guid id, ClaimsPrincipal user, IInterestService service, CancellationToken cancellationToken) =>
            service.DeclineAsync(user.ReadUserId(), user.ReadUserId(), id, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/{id:guid}/withdraw", (Guid id, ClaimsPrincipal user, IInterestService service, CancellationToken cancellationToken) =>
            service.WithdrawAsync(user.ReadUserId(), user.ReadUserId(), id, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
    }
}
