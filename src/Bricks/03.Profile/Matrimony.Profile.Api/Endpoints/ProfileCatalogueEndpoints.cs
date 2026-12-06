using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileCatalogueEndpoints
{
    public static void MapProfileCatalogueEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}", (Guid id, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            service.FindCardAsync(id, user.IsStaff(), cancellationToken).ToOkOrNotFoundAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapGet("/{id:guid}/view", (Guid id, ClaimsPrincipal user, IProfileViewService service, CancellationToken cancellationToken) =>
            service.ViewAsync(id, user.ReadUserId(), cancellationToken).ToOkOrNotFoundAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapGet("/", (IMemberProfileService service, CancellationToken cancellationToken) =>
            service.ListAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
        group.MapGet("/statistics", (IMemberProfileService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).AllowAnonymous();
    }
}
