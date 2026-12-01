using System.Security.Claims;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Profile.Api.Endpoints;

public static class ProfileSearchEndpoints
{
    public static void MapSearchEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/search", (ProfileSearchRequest request, ClaimsPrincipal user, IMemberProfileService service, CancellationToken cancellationToken) =>
            service.SearchAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/staff-search", (ProfileSearchRequest request, IMemberProfileService service, CancellationToken cancellationToken) =>
            service.SearchAsStaffAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
    }
}
