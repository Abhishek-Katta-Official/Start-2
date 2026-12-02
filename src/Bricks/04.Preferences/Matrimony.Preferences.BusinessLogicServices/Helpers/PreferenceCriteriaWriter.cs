using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Preferences;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceCriteriaWriter(PreferenceFieldResolver fields, PreferenceChangeRecorder recorder, PreferenceEventWriter events)
{
    public async Task WriteAsync(PartnerPreference preference, IEnumerable<PreferenceCriterion> proposed, PreferenceCommand command, string? reason, CancellationToken cancellationToken)
    {
        var effective = await fields.ReadForMemberAsync(preference.OwnerUserId, cancellationToken);
        var normalized = PreferenceCriteriaEditor.NormalizeAll(proposed);
        var changes = PreferenceCriteriaDiff.List(preference.Criteria, normalized);
        PreferenceChangeRules.EnsureAllowed(changes, preference.PublishedCriteria, effective, command.Actor);
        Apply(preference, new PreferenceCriteriaUpdate(normalized, PreferenceCompletion.Calculate(normalized, effective), preference.CompletionPercent, changes), command, reason);
    }

    private void Apply(PartnerPreference preference, PreferenceCriteriaUpdate update, PreferenceCommand command, string? reason)
    {
        var correlationId = Guid.CreateVersion7();
        preference.ReplaceCriteria(update.Criteria, update.CompletionPercent);
        recorder.RecordCriteria(preference, update.Changes, command.Actor, reason, correlationId);
        events.Write(PreferenceEventTypes.PreferenceCriteriaUpdated, preference, PreferenceCriteriaDiff.ListFieldCodes(update.Changes), correlationId);
        if (update.CompletionPercent != update.CompletionBefore) events.Write(PreferenceEventTypes.PreferenceCompletenessChanged, preference, [], correlationId);
    }
}
