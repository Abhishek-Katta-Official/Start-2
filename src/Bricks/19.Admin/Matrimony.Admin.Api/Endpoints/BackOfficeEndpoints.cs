using System.Security.Claims;
using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Admin.Api.Endpoints;

public static class BackOfficeEndpoints
{
    public static IEndpointRouteBuilder MapBackOfficeEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/admin/back-office").WithTags("Admin").RequireAuthorization(AuthorizationPolicies.PlatformAdmin);
        group.MapGet("/", (IBackOfficeService service, CancellationToken cancellationToken) => service.ListAsync(cancellationToken).ToOkAsync());
        group.MapPost("/", (OpenBackOfficeCaseRequest request, ClaimsPrincipal user, IBackOfficeService service, CancellationToken cancellationToken) =>
            service.OpenAsync(request, user.ReadUserId(), cancellationToken).ToOkAsync());
        group.MapPost("/{id:guid}/{decision}", (Guid id, string decision, DecideBackOfficeCaseRequest request, ClaimsPrincipal user, IBackOfficeService service, CancellationToken cancellationToken) =>
            service.DecideAsync(id, decision, request, user.ReadUserId(), cancellationToken).ToOkAsync());
        return endpoints;
    }
}
