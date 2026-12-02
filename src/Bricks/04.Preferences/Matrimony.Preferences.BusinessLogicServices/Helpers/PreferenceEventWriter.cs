using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.SharedKernel.Preferences;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceEventWriter(IPreferenceOutboxRepository outbox, PreferenceClock clock)
{
    public void Write(string eventType, PartnerPreference preference, IReadOnlyList<string> changedFieldCodes, Guid correlationId) =>
        outbox.Add(PreferenceOutboxMessage.Create(eventType, preference.Id, preference.OwnerUserId, PreferenceJsonText.Write(new
        {
            preference.PreferenceNumber,
            preference.ProfileId,
            Status = preference.Status.ToString(),
            VersionNumber = preference.CurrentVersionNumber,
            preference.CompletionPercent,
            ChangedFieldCodes = changedFieldCodes,
            CorrelationId = correlationId,
        })!, clock.Now));

    public void WriteConfiguration(string scope, Guid? scopeId, int revision) =>
        outbox.Add(PreferenceOutboxMessage.Create(PreferenceEventTypes.PreferenceConfigurationChanged, Guid.Empty, Guid.Empty, PreferenceJsonText.Write(new { Scope = scope, ScopeId = scopeId, Revision = revision })!, clock.Now));
}
