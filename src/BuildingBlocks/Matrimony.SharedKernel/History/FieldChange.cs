namespace Matrimony.SharedKernel.History;

public sealed record FieldChange(
    string Source,
    string EntityName,
    Guid EntityId,
    Guid SubjectUserId,
    string Field,
    string? OldValue,
    string? NewValue,
    string ChangedBy,
    DateTimeOffset ChangedOn);
