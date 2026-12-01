using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Member.Api.Endpoints;

public static class StaffMemberEndpoints
{
    public static void MapStaffMemberEndpoints(this RouteGroupBuilder group)
    {
        var member = group.MapGroup("/users/{userId:guid}").RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.PROFILE.UPDATE"));
        member.MapGet("/", (Guid userId, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.FindMineAsync(userId, cancellationToken).ToOkOrNotFoundAsync());
        member.MapPut("/", (Guid userId, StartMemberRequest request, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.StartAsync(userId, request, cancellationToken).ToOkAsync());
        member.MapPut("/bureau", (Guid userId, AssignBureauRequest request, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.AssignBureauAsync(userId, request, cancellationToken).ToOkAsync());
        member.MapPut("/status", (Guid userId, ChangeMemberStatusRequest request, IMemberAccountService service, CancellationToken cancellationToken) =>
            service.ChangeStatusAsync(userId, request, cancellationToken).ToOkAsync());
    }
}
