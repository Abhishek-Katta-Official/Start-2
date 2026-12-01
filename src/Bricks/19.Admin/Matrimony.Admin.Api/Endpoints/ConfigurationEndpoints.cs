using System.Security.Claims;
using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Endpoints;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Admin.Api.Endpoints;

public static class ConfigurationEndpoints
{
    public static IEndpointRouteBuilder MapConfigurationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/admin/configuration").WithTags("Admin").RequireAuthorization(AuthorizationPolicies.PlatformAdmin);
        group.MapGet("/", (IConfigurationService service, CancellationToken cancellationToken) => service.ListAsync(cancellationToken).ToOkAsync());
        group.MapGet("/{area}/{key}", (string area, string key, IConfigurationService service, CancellationToken cancellationToken) => service.FindAsync(area, key, cancellationToken).ToOkOrNotFoundAsync());
        group.MapPut("/{area}/{key}", (string area, string key, SaveConfigurationRequest request, IConfigurationService service, CancellationToken cancellationToken) => service.SaveDraftAsync(area, key, request, cancellationToken).ToOkAsync());
        group.MapPublishingEndpoints();
        return endpoints.MapPublishedPortalUiEndpoint();
    }

    private static void MapPublishingEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/{area}/{key}/publish", (string area, string key, ClaimsPrincipal user, IConfigurationService service, CancellationToken cancellationToken) => service.PublishAsync(area, key, user.ReadUserId(), cancellationToken).ToOkAsync());
        group.MapPost("/{area}/{key}/discard", (string area, string key, IConfigurationService service, CancellationToken cancellationToken) => service.DiscardDraftAsync(area, key, cancellationToken).ToOkAsync());
    }

    private static IEndpointRouteBuilder MapPublishedPortalUiEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/admin/portal-ui/{portal}", (string portal, IConfigurationService service, CancellationToken cancellationToken) =>
            service.ReadPublishedPortalUiAsync(portal, cancellationToken).ToOkOrNotFoundAsync()).WithTags("Admin").AllowAnonymous();
        return endpoints;
    }
}
