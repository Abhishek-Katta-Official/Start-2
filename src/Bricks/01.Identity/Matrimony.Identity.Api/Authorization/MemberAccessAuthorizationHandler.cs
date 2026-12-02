using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Identity.Api.Authorization;

public sealed class MemberAccessAuthorizationHandler(IHttpContextAccessor accessor) : AuthorizationHandler<MemberAccessRequirement>
{
    private static readonly string[] MemberRouteKeys = ["memberUserId", "userId"];

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, MemberAccessRequirement requirement)
    {
        var services = accessor.HttpContext?.RequestServices;
        var actorUserId = Guid.TryParse(context.User.FindFirst(ClaimsPrincipalReader.UserIdClaim)?.Value, out var id) ? id : Guid.Empty;
        var memberUserId = Guid.TryParse(MemberRouteKeys.Select(key => accessor.HttpContext?.GetRouteValue(key)?.ToString()).FirstOrDefault(value => value is not null), out var member) ? member : Guid.Empty;
        if (services is not null && actorUserId != Guid.Empty && memberUserId != Guid.Empty && (await StaffMemberScope.HasScopedPermissionAsync(services, actorUserId, memberUserId, requirement.PermissionCode) || await CanActForMemberAsync(services, actorUserId, memberUserId, requirement))) context.Succeed(requirement);
    }

    private static async Task<bool> CanActForMemberAsync(IServiceProvider services, Guid actorUserId, Guid memberUserId, MemberAccessRequirement requirement) =>
        services.GetService<IMemberAccessReader>() is { } reader && await reader.CanActForAsync(actorUserId, memberUserId, requirement.Area, CancellationToken.None);
}
