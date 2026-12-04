using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceCriteriaService(
    PreferenceLoader loader,
    PreferenceAccessGuard access,
    PreferenceCreator creator,
    PreferenceCriteriaWriter writer,
    PreferenceCommitter committer,
    PreferenceResponseBuilder responses,
    PreferenceTemplateApplier templates) : IPreferenceCriteriaService
{
    public Task<PreferenceSetResponse> AddAsync(PreferenceCommand command, PreferenceCriterionRequest request, CancellationToken cancellationToken) =>
        EditAsync(command, preference => PreferenceCriteriaEditor.Apply(preference.Criteria, [request with { Id = null }], []), null, cancellationToken);

    public Task<PreferenceSetResponse> UpdateAsync(PreferenceCommand command, Guid criterionId, PreferenceCriterionRequest request, CancellationToken cancellationToken) =>
        EditAsync(command, preference => PreferenceCriteriaEditor.Apply(preference.Criteria, [request with { Id = PreferenceCriteriaEditor.RequireCriterion(preference.Criteria, criterionId).Id }], []), null, cancellationToken);

    public Task<PreferenceSetResponse> RemoveAsync(PreferenceCommand command, Guid criterionId, CancellationToken cancellationToken) =>
        EditAsync(command, preference => PreferenceCriteriaEditor.Apply(preference.Criteria, [], [PreferenceCriteriaEditor.RequireCriterion(preference.Criteria, criterionId).Id]), null, cancellationToken);

    public Task<PreferenceSetResponse> SaveBulkAsync(PreferenceCommand command, SavePreferenceCriteriaRequest request, CancellationToken cancellationToken) =>
        EditAsync(command, preference => PreferenceCriteriaEditor.Apply(preference.Criteria, request.Criteria ?? [], request.RemovedIds ?? []), request.Reason, cancellationToken);

    public async Task<PreferenceSetResponse> ApplyTemplateAsync(PreferenceCommand command, Guid templateId, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.Update, cancellationToken);
        var preference = await creator.FindOrCreateAsync(command, cancellationToken);
        await templates.ApplyAsync(preference, templateId, command, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildAsync(preference, command, cancellationToken);
    }

    private async Task<PreferenceSetResponse> EditAsync(PreferenceCommand command, Func<PartnerPreference, IReadOnlyList<PreferenceCriterion>> build, string? reason, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, PreferencePermissions.Update, cancellationToken);
        var preference = await loader.RequireAsync(command, cancellationToken);
        await writer.WriteAsync(preference, build(preference), command, reason, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildAsync(preference, command, cancellationToken);
    }
}
