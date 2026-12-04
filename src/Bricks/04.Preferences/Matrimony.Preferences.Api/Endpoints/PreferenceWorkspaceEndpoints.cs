using Matrimony.Endpoints;
using Matrimony.Preferences.Api.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.DTOs.Requests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Matrimony.Preferences.Api.Endpoints;

public static class PreferenceWorkspaceEndpoints
{
    public static void MapWorkspaceEndpoints(this RouteGroupBuilder group, PreferenceTarget target)
    {
        group.MapSetEndpoints(target);
        group.MapCriteriaEndpoints(target);
        group.MapLifecycleEndpoints(target);
        group.MapVersionEndpoints(target);
    }

    private static void MapSetEndpoints(this RouteGroupBuilder group, PreferenceTarget target)
    {
        group.MapGet("/", (HttpContext http, IPartnerPreferenceService service, CancellationToken cancellationToken) => service.FindAsync(target.Read(http), cancellationToken).ToOkOrNotFoundAsync());
        group.MapPost("/", (HttpContext http, CreatePreferenceSetRequest request, IPartnerPreferenceService service, CancellationToken cancellationToken) => service.CreateAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        group.MapPut("/", (HttpContext http, PartnerPreferenceRequest request, IPartnerPreferenceService service, CancellationToken cancellationToken) => service.SaveLegacyAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        group.MapPut("/settings", (HttpContext http, PreferenceSettingsRequest request, IPartnerPreferenceService service, CancellationToken cancellationToken) => service.ChangeSettingsAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        group.MapPost("/validate", (HttpContext http, IPartnerPreferenceService service, CancellationToken cancellationToken) => service.ValidateAsync(target.Read(http), cancellationToken).ToOkAsync());
        group.MapGet("/summary", (HttpContext http, IPartnerPreferenceService service, CancellationToken cancellationToken) => service.SummarizeAsync(target.Read(http), cancellationToken).ToOkAsync());
    }

    private static void MapCriteriaEndpoints(this RouteGroupBuilder group, PreferenceTarget target)
    {
        group.MapPost("/criteria", (HttpContext http, PreferenceCriterionRequest request, IPreferenceCriteriaService service, CancellationToken cancellationToken) => service.AddAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        group.MapPut("/criteria/{criterionId:guid}", (HttpContext http, Guid criterionId, PreferenceCriterionRequest request, IPreferenceCriteriaService service, CancellationToken cancellationToken) => service.UpdateAsync(target.Read(http), criterionId, request, cancellationToken).ToOkAsync());
        group.MapDelete("/criteria/{criterionId:guid}", (HttpContext http, Guid criterionId, IPreferenceCriteriaService service, CancellationToken cancellationToken) => service.RemoveAsync(target.Read(http), criterionId, cancellationToken).ToOkAsync());
        group.MapPost("/criteria/bulk", (HttpContext http, SavePreferenceCriteriaRequest request, IPreferenceCriteriaService service, CancellationToken cancellationToken) => service.SaveBulkAsync(target.Read(http), request, cancellationToken).ToOkAsync());
        group.MapPost("/templates/{templateId:guid}/apply", (HttpContext http, Guid templateId, IPreferenceCriteriaService service, CancellationToken cancellationToken) => service.ApplyTemplateAsync(target.Read(http), templateId, cancellationToken).ToOkAsync());
        group.MapGet("/configuration", (HttpContext http, IPreferenceConfigurationService service, CancellationToken cancellationToken) => service.ReadForMemberAsync(target.Read(http), cancellationToken).ToOkAsync());
    }

    private static void MapLifecycleEndpoints(this RouteGroupBuilder group, PreferenceTarget target)
    {
        group.MapPost("/activate", (HttpContext http, ActivatePreferencesRequest? request, IPreferenceLifecycleService service, CancellationToken cancellationToken) => service.ActivateAsync(target.Read(http), request ?? new ActivatePreferencesRequest(), cancellationToken).ToOkAsync());
        group.MapPost("/pause", (HttpContext http, PreferenceReasonRequest? request, IPreferenceLifecycleService service, CancellationToken cancellationToken) => service.PauseAsync(target.Read(http), request ?? new PreferenceReasonRequest(null), cancellationToken).ToOkAsync());
        group.MapPost("/archive", (HttpContext http, PreferenceReasonRequest? request, IPreferenceLifecycleService service, CancellationToken cancellationToken) => service.ArchiveAsync(target.Read(http), request ?? new PreferenceReasonRequest(null), cancellationToken).ToOkAsync());
        group.MapPost("/restore", (HttpContext http, PreferenceReasonRequest? request, IPreferenceLifecycleService service, CancellationToken cancellationToken) => service.RestoreAsync(target.Read(http), request ?? new PreferenceReasonRequest(null), cancellationToken).ToOkAsync());
        group.MapPost("/confirm", (HttpContext http, IPreferenceLifecycleService service, CancellationToken cancellationToken) => service.ConfirmAsync(target.Read(http), cancellationToken).ToOkAsync());
    }

    private static void MapVersionEndpoints(this RouteGroupBuilder group, PreferenceTarget target)
    {
        group.MapGet("/versions", (HttpContext http, IPreferenceVersionService service, CancellationToken cancellationToken) => service.ListVersionsAsync(target.Read(http), cancellationToken).ToOkAsync());
        group.MapGet("/versions/{versionNumber:int}", (HttpContext http, int versionNumber, IPreferenceVersionService service, CancellationToken cancellationToken) => service.FindVersionAsync(target.Read(http), versionNumber, cancellationToken).ToOkAsync());
        group.MapPost("/versions/{versionNumber:int}/restore", (HttpContext http, int versionNumber, IPreferenceVersionService service, CancellationToken cancellationToken) => service.RestoreVersionAsync(target.Read(http), versionNumber, cancellationToken).ToOkAsync());
        group.MapGet("/active-version", (HttpContext http, IPreferenceVersionService service, CancellationToken cancellationToken) => service.FindActiveVersionAsync(target.Read(http), cancellationToken).ToOkOrNotFoundAsync());
        group.MapGet("/history", (HttpContext http, IPreferenceVersionService service, CancellationToken cancellationToken) => service.ListHistoryAsync(target.Read(http), cancellationToken).ToOkAsync());
    }
}
