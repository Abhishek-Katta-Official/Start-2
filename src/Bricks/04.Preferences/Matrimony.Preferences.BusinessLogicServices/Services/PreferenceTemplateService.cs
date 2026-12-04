using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceTemplateService(
    IPreferenceTemplateRepository templates,
    IMemberPlacementReader placements,
    PreferenceStaffScope staff,
    PreferenceConfigurationAuthority authority,
    PreferenceTemplateValidator validator,
    PreferenceCommitter committer,
    PreferenceClock clock) : IPreferenceTemplateService
{
    public async Task<IReadOnlyList<PreferenceTemplateResponse>> ListAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        var all = await templates.ListAsync(cancellationToken);
        var managesTemplates = await staff.HasPermissionAsync(actorUserId, PreferencePermissions.TemplateManage, cancellationToken);
        var tenantId = (await placements.ReadAsync(actorUserId, cancellationToken)).TenantId;
        return all.Where(template => managesTemplates || template.IsAvailableTo(tenantId)).Select(template => template.MapToResponse()).ToList();
    }

    public async Task<PreferenceTemplateResponse> FindAsync(Guid templateId, Guid actorUserId, CancellationToken cancellationToken) =>
        (await ListAsync(actorUserId, cancellationToken)).FirstOrDefault(template => template.Id == templateId) ?? throw PreferenceErrors.TemplateNotFound();

    public async Task<PreferenceTemplateResponse> CreateAsync(PreferenceTemplateRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var scope = EnumReader.ReadOptional<PreferenceConfigurationScope>(request.Scope, "Scope") ?? PreferenceConfigurationScope.Platform;
        var tenantId = await authority.EnsureAsync(actorUserId, scope, request.ScopeId, cancellationToken);
        var template = templates.Add(PreferenceTemplate.Create(scope, request.ScopeId));
        template.Change(request.Name.Trim(), request.Description?.Trim(), await validator.ValidateAsync(request, tenantId, cancellationToken), request.IsActive);
        await committer.CommitAsync(cancellationToken);
        return template.MapToResponse();
    }

    public async Task<PreferenceTemplateResponse> UpdateAsync(Guid templateId, PreferenceTemplateRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var template = await RequireManagedAsync(templateId, actorUserId, cancellationToken);
        template.Change(request.Name.Trim(), request.Description?.Trim(), await validator.ValidateAsync(request, template.ScopeId, cancellationToken), request.IsActive);
        await committer.CommitAsync(cancellationToken);
        return template.MapToResponse();
    }

    public async Task<PreferenceTemplateResponse> PublishAsync(Guid templateId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var template = await RequireManagedAsync(templateId, actorUserId, cancellationToken);
        template.Publish(clock.Now);
        await committer.CommitAsync(cancellationToken);
        return template.MapToResponse();
    }

    private async Task<PreferenceTemplate> RequireManagedAsync(Guid templateId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var template = await templates.FindAsync(templateId, cancellationToken) ?? throw PreferenceErrors.TemplateNotFound();
        await authority.EnsureAsync(actorUserId, template.Scope, template.ScopeId, cancellationToken);
        return template;
    }
}
