using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PreferenceChangeAudit : AuditableEntity
{
    private PreferenceChangeAudit()
    {
    }

    public Guid PreferenceSetId { get; private set; }

    public int? VersionNumber { get; private set; }

    public string FieldCode { get; private set; } = string.Empty;

    public string Action { get; private set; } = string.Empty;

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public PreferenceChangeSource ChangeSource { get; private set; }

    public Guid ChangedByUserId { get; private set; }

    public DateTimeOffset ChangedOn { get; private set; }

    public string? Reason { get; private set; }

    public Guid CorrelationId { get; private set; }

    public static PreferenceChangeAudit Record(PartnerPreference preference, PreferenceAuditEntry entry) => new()
    {
        PreferenceSetId = preference.Id,
        VersionNumber = preference.CurrentVersionNumber,
        FieldCode = entry.FieldCode,
        Action = entry.Action,
        OldValue = entry.OldValue,
        NewValue = entry.NewValue,
        ChangeSource = entry.Source,
        ChangedByUserId = entry.ChangedByUserId,
        ChangedOn = entry.ChangedOn,
        Reason = entry.Reason,
        CorrelationId = entry.CorrelationId,
    };
}
