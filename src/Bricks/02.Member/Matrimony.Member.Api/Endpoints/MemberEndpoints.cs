using System.Security.Claims;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Member.Api.Endpoints;

public static class MemberEndpoints
{
    public static IEndpointRouteBuilder MapMemberEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/members").WithTags("Member");
        var mine = group.MapGroup("/me").RequireAuthorization(AuthorizationPolicies.SignedIn);

        mine.MapGet("/", async (ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            await service.FindMineAsync(user.ReadUserId(), cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound());

        mine.MapPut("/", async (StartMemberRequest request, ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.StartAsync(user.ReadUserId(), request, cancellationToken)));

        mine.MapPut("/path", async (ChoosePathRequest request, ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ChoosePathAsync(user.ReadUserId(), request, cancellationToken)));

        mine.MapPut("/bureau", async (AssignBureauRequest request, ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.AssignBureauAsync(user.ReadUserId(), request, cancellationToken)));

        group.MapGet("/assigned", async (Guid matchmakerId, IMemberAccountService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAssignedAsync(matchmakerId, cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/", async (IMemberAccountService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.ListAsync(cancellationToken)))
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/{id:guid}", async (Guid id, IMemberAccountService service, CancellationToken cancellationToken) =>
            await service.FindAsync(id, cancellationToken) is { } response
                ? Results.Ok(response)
                : Results.NotFound())
            .RequireAuthorization(AuthorizationPolicies.Staff);

        group.MapGet("/statistics", async (IMemberAccountService service, CancellationToken cancellationToken) =>
            Results.Ok(await service.CalculateStatisticsAsync(cancellationToken)));

        return endpoints;
    }
}
