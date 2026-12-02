using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceChangeRecorder(IPreferenceChangeAuditRepository audits, PreferenceClock clock)
{
    public const string SetFieldCode = "SET";

    public void RecordCriteria(PartnerPreference preference, IReadOnlyList<PreferenceCriterionChange> changes, PreferenceActor actor, string? reason, Guid correlationId) =>
        audits.AddRange(changes.Select(change => PreferenceChangeAudit.Record(preference, Entry(change.FieldCode, Describe(change), PreferenceJsonText.Write(change.Before), PreferenceJsonText.Write(change.After), actor, reason, correlationId))));

    public void RecordAction(PartnerPreference preference, string action, string? oldValue, string? newValue, PreferenceActor actor, string? reason, Guid correlationId) =>
        audits.AddRange([PreferenceChangeAudit.Record(preference, Entry(SetFieldCode, action, oldValue, newValue, actor, reason, correlationId))]);

    private PreferenceAuditEntry Entry(string fieldCode, string action, string? oldValue, string? newValue, PreferenceActor actor, string? reason, Guid correlationId) =>
        new(fieldCode, action, oldValue, newValue, actor.Source, actor.UserId, clock.Now, reason.TrimToNull(), correlationId);

    private static string Describe(PreferenceCriterionChange change) =>
        change.Before is null ? "Added" : change.After is null ? "Removed" : "Changed";
}
