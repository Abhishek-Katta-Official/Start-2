using System.Security.Claims;
using Matrimony.Endpoints;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Preferences.Api.Endpoints;

public static class PreferenceTemplateEndpoints
{
    public static void MapTemplateEndpoints(this RouteGroupBuilder group)
    {
        var templates = group.MapGroup("/templates");
        templates.MapGet("/", (ClaimsPrincipal user, IPreferenceTemplateService service, CancellationToken cancellationToken) => service.ListAsync(user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        templates.MapGet("/{templateId:guid}", (Guid templateId, ClaimsPrincipal user, IPreferenceTemplateService service, CancellationToken cancellationToken) => service.FindAsync(templateId, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.SignedIn);
        templates.MapPost("/", (PreferenceTemplateRequest request, ClaimsPrincipal user, IPreferenceTemplateService service, CancellationToken cancellationToken) => service.CreateAsync(request, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PreferencePermissions.TemplateManage));
        templates.MapPut("/{templateId:guid}", (Guid templateId, PreferenceTemplateRequest request, ClaimsPrincipal user, IPreferenceTemplateService service, CancellationToken cancellationToken) => service.UpdateAsync(templateId, request, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PreferencePermissions.TemplateManage));
        templates.MapPost("/{templateId:guid}/publish", (Guid templateId, ClaimsPrincipal user, IPreferenceTemplateService service, CancellationToken cancellationToken) => service.PublishAsync(templateId, user.ReadUserId(), cancellationToken).ToOkAsync()).RequireAuthorization(AuthorizationPolicies.Permission(PreferencePermissions.TemplateManage));
    }
}
