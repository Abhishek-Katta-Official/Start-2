using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Preferences;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceTemplateApplier(IPreferenceTemplateRepository templates, IMemberPlacementReader placements, PreferenceCriteriaWriter writer, PreferenceEventWriter events)
{
    public async Task ApplyAsync(PartnerPreference preference, Guid templateId, PreferenceCommand command, CancellationToken cancellationToken)
    {
        var placement = await placements.ReadAsync(preference.OwnerUserId, cancellationToken);
        var template = await templates.FindAsync(templateId, cancellationToken) is { } found && found.IsAvailableTo(placement.TenantId) ? found : throw PreferenceErrors.TemplateNotFound();
        await writer.WriteAsync(preference, PreferenceMatchRules.MergeTemplate(preference.Criteria, template.Criteria), command, $"Template {template.Name}", cancellationToken);
        events.Write(PreferenceEventTypes.PreferenceTemplateApplied, preference, template.Criteria.Select(criterion => criterion.FieldCode).ToList(), Guid.CreateVersion7());
    }
}
