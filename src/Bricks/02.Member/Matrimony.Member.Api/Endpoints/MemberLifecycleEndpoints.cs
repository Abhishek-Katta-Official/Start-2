using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Member.Api.Endpoints;

public static class MemberLifecycleEndpoints
{
    private static readonly string[] Actions = ["activate", "suspend", "reactivate", "inactivate", "mark-incomplete"];

    public static void MapMemberLifecycleEndpoints(this RouteGroupBuilder group)
    {
        var member = group.MapGroup("/{memberId:guid}").RequireAuthorization(AuthorizationPolicies.SignedIn);
        foreach (var action in Actions)
        {
            member.MapPost($"/{action}", (Guid memberId, LifecycleRequest request, ClaimsPrincipal user, IMemberLifecycleService service, CancellationToken cancellationToken) =>
                service.ApplyAsync(user.ReadUserId(), memberId, action, request, cancellationToken).ToOkAsync());
        }
        member.MapPost("/close", (Guid memberId, LifecycleRequest request, ClaimsPrincipal user, IMemberClosureService service, CancellationToken cancellationToken) =>
            service.CloseAsync(user.ReadUserId(), memberId, request, cancellationToken).ToOkAsync());
        member.MapGet("/status-history", (Guid memberId, ClaimsPrincipal user, IMemberLifecycleService service, CancellationToken cancellationToken) =>
            service.ListStatusHistoryAsync(user.ReadUserId(), memberId, cancellationToken).ToOkAsync());
        group.MapGet("/deletion-requests", (ClaimsPrincipal user, IMemberClosureService service, CancellationToken cancellationToken) =>
            service.ListOpenAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.DELETE.REVIEW"));
    }
}
