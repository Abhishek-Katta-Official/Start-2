using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Authorization;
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
        if (services is null || actorUserId == Guid.Empty) return;
        if (await HasPermissionAsync(services, actorUserId, requirement) || await CanActForMemberAsync(services, actorUserId, requirement)) context.Succeed(requirement);
    }

    private static Task<bool> HasPermissionAsync(IServiceProvider services, Guid actorUserId, MemberAccessRequirement requirement) =>
        services.GetRequiredService<IPermissionReader>().HasPermissionAsync(actorUserId, requirement.PermissionCode, CancellationToken.None);

    private async Task<bool> CanActForMemberAsync(IServiceProvider services, Guid actorUserId, MemberAccessRequirement requirement)
    {
        var routeValue = MemberRouteKeys.Select(key => accessor.HttpContext?.GetRouteValue(key)?.ToString()).FirstOrDefault(value => value is not null);
        var reader = services.GetService<IMemberAccessReader>();
        return reader is not null && Guid.TryParse(routeValue, out var memberUserId)
            && await reader.CanActForAsync(actorUserId, memberUserId, requirement.Area, CancellationToken.None);
    }
}
