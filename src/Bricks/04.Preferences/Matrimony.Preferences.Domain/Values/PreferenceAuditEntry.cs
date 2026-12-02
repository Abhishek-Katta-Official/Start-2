using Matrimony.Preferences.Domain.Enums;

namespace Matrimony.Preferences.Domain.Values;

public sealed record PreferenceAuditEntry(string FieldCode, string Action, string? OldValue, string? NewValue, PreferenceChangeSource Source, Guid ChangedByUserId, DateTimeOffset ChangedOn, string? Reason, Guid CorrelationId);
