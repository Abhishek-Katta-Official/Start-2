using Matrimony.Endpoints;
using Matrimony.Preferences.Api.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Matrimony.Preferences.Api.Controllers;

public abstract class PreferenceWorkspaceControllerBase(IPartnerPreferenceService partnerPreferenceService, IPreferenceCriteriaService preferenceCriteriaService, IPreferenceConfigurationService preferenceConfigurationService, IPreferenceLifecycleService preferenceLifecycleService, IPreferenceVersionService preferenceVersionService) : ControllerBase
{
    protected abstract PreferenceTarget Target { get; }

    [HttpGet]
    public Task<IResult> FindAsync(CancellationToken cancellationToken) =>
        partnerPreferenceService.FindAsync(Target.Read(HttpContext), cancellationToken).ToOkOrNotFoundAsync();

    [HttpPost]
    public Task<IResult> CreateAsync(CreatePreferenceSetRequest request, CancellationToken cancellationToken) =>
        partnerPreferenceService.CreateAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPut]
    public Task<IResult> SaveLegacyAsync(PartnerPreferenceRequest request, CancellationToken cancellationToken) =>
        partnerPreferenceService.SaveLegacyAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPut("settings")]
    public Task<IResult> ChangeSettingsAsync(PreferenceSettingsRequest request, CancellationToken cancellationToken) =>
        partnerPreferenceService.ChangeSettingsAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPost("validate")]
    public Task<IResult> ValidateAsync(CancellationToken cancellationToken) =>
        partnerPreferenceService.ValidateAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("summary")]
    public Task<IResult> SummarizeAsync(CancellationToken cancellationToken) =>
        partnerPreferenceService.SummarizeAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpPost("criteria")]
    public Task<IResult> AddAsync(PreferenceCriterionRequest request, CancellationToken cancellationToken) =>
        preferenceCriteriaService.AddAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPut("criteria/{criterionId:guid}")]
    public Task<IResult> UpdateAsync(Guid criterionId, PreferenceCriterionRequest request, CancellationToken cancellationToken) =>
        preferenceCriteriaService.UpdateAsync(Target.Read(HttpContext), criterionId, request, cancellationToken).ToOkAsync();

    [HttpDelete("criteria/{criterionId:guid}")]
    public Task<IResult> RemoveAsync(Guid criterionId, CancellationToken cancellationToken) =>
        preferenceCriteriaService.RemoveAsync(Target.Read(HttpContext), criterionId, cancellationToken).ToOkAsync();

    [HttpPost("criteria/bulk")]
    public Task<IResult> SaveBulkAsync(SavePreferenceCriteriaRequest request, CancellationToken cancellationToken) =>
        preferenceCriteriaService.SaveBulkAsync(Target.Read(HttpContext), request, cancellationToken).ToOkAsync();

    [HttpPost("templates/{templateId:guid}/apply")]
    public Task<IResult> ApplyTemplateAsync(Guid templateId, CancellationToken cancellationToken) =>
        preferenceCriteriaService.ApplyTemplateAsync(Target.Read(HttpContext), templateId, cancellationToken).ToOkAsync();

    [HttpGet("configuration")]
    public Task<IResult> ReadForMemberAsync(CancellationToken cancellationToken) =>
        preferenceConfigurationService.ReadForMemberAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpPost("activate")]
    public Task<IResult> ActivateAsync(ActivatePreferencesRequest? request, CancellationToken cancellationToken) =>
        preferenceLifecycleService.ActivateAsync(Target.Read(HttpContext), request ?? new ActivatePreferencesRequest(), cancellationToken).ToOkAsync();

    [HttpPost("pause")]
    public Task<IResult> PauseAsync(PreferenceReasonRequest? request, CancellationToken cancellationToken) =>
        preferenceLifecycleService.PauseAsync(Target.Read(HttpContext), request ?? new PreferenceReasonRequest(null), cancellationToken).ToOkAsync();

    [HttpPost("archive")]
    public Task<IResult> ArchiveAsync(PreferenceReasonRequest? request, CancellationToken cancellationToken) =>
        preferenceLifecycleService.ArchiveAsync(Target.Read(HttpContext), request ?? new PreferenceReasonRequest(null), cancellationToken).ToOkAsync();

    [HttpPost("restore")]
    public Task<IResult> RestoreAsync(PreferenceReasonRequest? request, CancellationToken cancellationToken) =>
        preferenceLifecycleService.RestoreAsync(Target.Read(HttpContext), request ?? new PreferenceReasonRequest(null), cancellationToken).ToOkAsync();

    [HttpPost("confirm")]
    public Task<IResult> ConfirmAsync(CancellationToken cancellationToken) =>
        preferenceLifecycleService.ConfirmAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("versions")]
    public Task<IResult> ListVersionsAsync(CancellationToken cancellationToken) =>
        preferenceVersionService.ListVersionsAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();

    [HttpGet("versions/{versionNumber:int}")]
    public Task<IResult> FindVersionAsync(int versionNumber, CancellationToken cancellationToken) =>
        preferenceVersionService.FindVersionAsync(Target.Read(HttpContext), versionNumber, cancellationToken).ToOkAsync();

    [HttpPost("versions/{versionNumber:int}/restore")]
    public Task<IResult> RestoreVersionAsync(int versionNumber, CancellationToken cancellationToken) =>
        preferenceVersionService.RestoreVersionAsync(Target.Read(HttpContext), versionNumber, cancellationToken).ToOkAsync();

    [HttpGet("active-version")]
    public Task<IResult> FindActiveVersionAsync(CancellationToken cancellationToken) =>
        preferenceVersionService.FindActiveVersionAsync(Target.Read(HttpContext), cancellationToken).ToOkOrNotFoundAsync();

    [HttpGet("history")]
    public Task<IResult> ListHistoryAsync(CancellationToken cancellationToken) =>
        preferenceVersionService.ListHistoryAsync(Target.Read(HttpContext), cancellationToken).ToOkAsync();
}
