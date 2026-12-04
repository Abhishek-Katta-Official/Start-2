using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Search.Api.Endpoints;

public static class SearchAdministrationEndpoints
{
    public static void MapSearchConfigurationEndpoints(this RouteGroupBuilder group)
    {
        var configuration = group.MapGroup("/configuration");
        configuration.MapGet("/fields", (Guid? tenantId, Guid? branchId, ISearchConfigurationService service, CancellationToken cancellationToken) =>
            service.ListEffectiveFieldsAsync(tenantId, branchId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SearchPermissions.ConfigView));
        configuration.MapGet("/{scope}", (string scope, Guid? scopeId, ClaimsPrincipal user, ISearchConfigurationService service, CancellationToken cancellationToken) =>
            service.ReadScopeAsync(scope, scopeId, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SearchPermissions.ConfigView));
        configuration.MapPut("/{scope}", (string scope, Guid? scopeId, ReplaceSearchFieldOverridesRequest request, ClaimsPrincipal user, ISearchConfigurationService service, CancellationToken cancellationToken) =>
            service.ReplaceScopeAsync(scope, scopeId, request, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SearchPermissions.ConfigPublish));
        configuration.MapGet("/{scope}/revisions", (string scope, Guid? scopeId, ClaimsPrincipal user, ISearchConfigurationService service, CancellationToken cancellationToken) =>
            service.ListRevisionsAsync(scope, scopeId, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SearchPermissions.ConfigView));
    }

    public static void MapSearchIndexEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/index/health", (ISearchIndexService service, CancellationToken cancellationToken) =>
            service.ReadHealthAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SearchPermissions.ConfigView));
        group.MapPost("/index/rebuild", (ISearchIndexService service, CancellationToken cancellationToken) =>
            service.RebuildAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(SearchPermissions.IndexRebuild));
        group.MapGet("/statistics", (ISavedSearchService service, CancellationToken cancellationToken) =>
            service.CalculateStatisticsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Staff);
    }
}
