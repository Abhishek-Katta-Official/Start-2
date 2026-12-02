namespace Matrimony.Preferences.DTOs.Responses;

public sealed record PreferenceChangeResponse(Guid Id, string FieldCode, string Action, string? OldValue, string? NewValue, string ChangeSource, Guid ChangedByUserId, DateTimeOffset ChangedOn, int? VersionNumber, string? Reason, Guid CorrelationId);
