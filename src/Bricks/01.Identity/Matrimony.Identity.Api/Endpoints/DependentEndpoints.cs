using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Identity.BusinessLogicServices.Interfaces;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Identity.Api.Endpoints;

public static class DependentEndpoints
{
    public static void MapDependentEndpoints(this RouteGroupBuilder group) =>
        group.MapPost("/dependents", (RegisterDependentRequest request, ClaimsPrincipal user, IUserAccountService service, CancellationToken cancellationToken) =>
            service.RegisterDependentAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
}
