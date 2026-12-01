using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Interest.Api.Endpoints;

public static class AssistedInterestEndpoints
{
    public static void MapAssistedInterestEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/", (Guid memberUserId, IInterestService service, CancellationToken cancellationToken) =>
            service.ListInboxAsync(memberUserId, cancellationToken).ToOkAsync());
        group.MapPost("/", (Guid memberUserId, SendInterestRequest request, ClaimsPrincipal user, IInterestService service, CancellationToken cancellationToken) =>
            service.SendAsync(memberUserId, user.ReadUserId(), request, cancellationToken).ToOkAsync());
        group.MapPost("/{id:guid}/accept", (Guid memberUserId, Guid id, ClaimsPrincipal user, IInterestService service, CancellationToken cancellationToken) =>
            service.AcceptAsync(memberUserId, user.ReadUserId(), id, cancellationToken).ToOkAsync());
        group.MapPost("/{id:guid}/decline", (Guid memberUserId, Guid id, ClaimsPrincipal user, IInterestService service, CancellationToken cancellationToken) =>
            service.DeclineAsync(memberUserId, user.ReadUserId(), id, cancellationToken).ToOkAsync());
        group.MapPost("/{id:guid}/withdraw", (Guid memberUserId, Guid id, ClaimsPrincipal user, IInterestService service, CancellationToken cancellationToken) =>
            service.WithdrawAsync(memberUserId, user.ReadUserId(), id, cancellationToken).ToOkAsync());
    }
}
