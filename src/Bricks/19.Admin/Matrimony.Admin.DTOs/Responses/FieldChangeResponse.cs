namespace Matrimony.Admin.DTOs.Responses;

public sealed record FieldChangeResponse(
    Guid Id,
    Guid SubjectUserId,
    string Area,
    string Field,
    string? OldValue,
    string? NewValue,
    string ChangedBy,
    DateTimeOffset ChangedOn,
    string Status,
    DateTimeOffset? RevertedOn);
