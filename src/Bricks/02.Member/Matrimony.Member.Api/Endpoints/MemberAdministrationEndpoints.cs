using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Member.Api.Endpoints;

public static class MemberAdministrationEndpoints
{
    public static void MapMemberAdministrationEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/sources", (IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.ListSourcesAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/sources", (SaveSourceRequest request, IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.CreateSourceAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.SOURCE.MANAGE"));
        group.MapPatch("/sources/{sourceId:guid}", (Guid sourceId, SaveSourceRequest request, IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.UpdateSourceAsync(sourceId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.SOURCE.MANAGE"));
        group.MapTagAdministrationEndpoints();
        group.MapConfigurationEndpoints();
    }

    private static void MapTagAdministrationEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/tags", (IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.ListTagsAsync(cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        group.MapPost("/tags", (SaveTagRequest request, IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.CreateTagAsync(request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.TAG.MANAGE"));
        group.MapPatch("/tags/{tagId:guid}", (Guid tagId, SaveTagRequest request, IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.UpdateTagAsync(tagId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.TAG.MANAGE"));
    }

    private static void MapConfigurationEndpoints(this RouteGroupBuilder group)
    {
        var configuration = group.MapGroup("/configuration");
        configuration.MapGet("/number-sequences", (ClaimsPrincipal user, IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.ListSequencesAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.CONFIG.MANAGE"));
        configuration.MapPost("/number-sequences", (SaveSequenceRequest request, ClaimsPrincipal user, IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.SaveSequenceAsync(user.ReadUserId(), null, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.CONFIG.MANAGE"));
        configuration.MapPut("/number-sequences/{sequenceId:guid}", (Guid sequenceId, SaveSequenceRequest request, ClaimsPrincipal user, IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.SaveSequenceAsync(user.ReadUserId(), sequenceId, request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.CONFIG.MANAGE"));
        configuration.MapFieldEndpoints();
    }

    private static void MapFieldEndpoints(this RouteGroupBuilder configuration)
    {
        configuration.MapGet("/fields", (Guid? tenantId, Guid? branchId, IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.ReadFieldConfigurationAsync(tenantId, branchId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        configuration.MapGet("/field-settings", (string scope, Guid? scopeId, IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.ListFieldSettingsAsync(scope, scopeId, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.CONFIG.MANAGE"));
        configuration.MapPut("/field-settings", (SaveFieldSettingsRequest request, ClaimsPrincipal user, IMemberAdministrationService service, CancellationToken cancellationToken) =>
            service.SaveFieldSettingsAsync(user.ReadUserId(), request, cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission("MEMBER.CONFIG.MANAGE"));
    }
}
