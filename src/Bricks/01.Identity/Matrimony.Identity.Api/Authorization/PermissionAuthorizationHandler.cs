using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Identity.Api.Authorization;

public sealed class PermissionAuthorizationHandler(IHttpContextAccessor accessor) : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        var reader = accessor.HttpContext?.RequestServices.GetService<IPermissionReader>();
        var userId = Guid.TryParse(context.User.FindFirst(ClaimsPrincipalReader.UserIdClaim)?.Value, out var id) ? id : Guid.Empty;
        if (reader is not null && userId != Guid.Empty && await reader.HasPermissionAsync(userId, requirement.PermissionCode, CancellationToken.None)) context.Succeed(requirement);
    }
}
