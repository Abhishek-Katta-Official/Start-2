using System.Security.Claims;
using Matrimony.Endpoints;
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
        group.MapGroup("/me").RequireAuthorization(AuthorizationPolicies.SignedIn).MapMineEndpoints();
        group.MapStaffEndpoints();
        group.MapStaffMemberEndpoints();
        group.MapMemberAreaEndpoints();
        return endpoints;
    }

    private static void MapMemberAreaEndpoints(this RouteGroupBuilder group)
    {
        group.MapMemberRecordEndpoints();
        group.MapMemberRegistrationEndpoints();
        group.MapMemberLifecycleEndpoints();
        group.MapMemberUserEndpoints();
        group.MapMemberTenantEndpoints();
        group.MapMemberAdministrationEndpoints();
    }

    private static void MapMineEndpoints(this RouteGroupBuilder mine)
    {
        mine.MapGet("/", (ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.FindMineAsync(user.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync());
        mine.MapPut("/", (StartMemberRequest request, ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.StartAsync(user.ReadUserId(), user.ReadUserId(), request, cancellationToken).ToOkAsync());
        mine.MapPut("/path", (ChoosePathRequest request, ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.ChoosePathAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync());
        mine.MapPut("/bureau", (AssignBureauRequest request, ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.AssignBureauAsync(user.ReadUserId(), user.ReadUserId(), request, cancellationToken).ToOkAsync());
        mine.MapGet("/memberships", (ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.ListMyMembershipsAsync(user.ReadUserId(), cancellationToken).ToOkAsync());
    }

    private static void MapStaffEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/assigned", (Guid matchmakerId, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.ListAssignedAsync(matchmakerId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/", (ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.ListAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/statistics", (IMemberAccountService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/options", (IMemberAccountService service) => Results.Ok(service.ReadOptions())).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapGet("/search", ([AsParameters] MemberSearchRequest request, ClaimsPrincipal user, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.SearchAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.VIEW"));
    }
}
