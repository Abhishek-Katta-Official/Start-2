using Matrimony.Admin.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.History;

namespace Matrimony.Admin.Domain.Entities;

public sealed class FieldChangeRecord : AuditableEntity
{
    private FieldChangeRecord()
    {
    }

    public string Source { get; private set; } = string.Empty;

    public string EntityName { get; private set; } = string.Empty;

    public Guid EntityId { get; private set; }

    public Guid SubjectUserId { get; private set; }

    public string Field { get; private set; } = string.Empty;

    public string? OldValue { get; private set; }

    public string? NewValue { get; private set; }

    public string ChangedBy { get; private set; } = string.Empty;

    public DateTimeOffset ChangedOn { get; private set; }

    public FieldChangeStatus Status { get; private set; }

    public DateTimeOffset? RevertedOn { get; private set; }

    public Guid? RevertedByUserId { get; private set; }

    public string Area => EntityName[(EntityName.LastIndexOf('.') + 1)..];

    public static FieldChangeRecord Record(FieldChange change) => new()
    {
        Source = change.Source,
        EntityName = change.EntityName,
        EntityId = change.EntityId,
        SubjectUserId = change.SubjectUserId,
        Field = change.Field,
        OldValue = change.OldValue,
        NewValue = change.NewValue,
        ChangedBy = change.ChangedBy,
        ChangedOn = change.ChangedOn,
        Status = FieldChangeStatus.Recorded
    };

    public FieldChange ToFieldChange() =>
        new(Source, EntityName, EntityId, SubjectUserId, Field, OldValue, NewValue, ChangedBy, ChangedOn);

    public void MarkReverted(Guid revertedByUserId, DateTimeOffset now)
    {
        if (Status == FieldChangeStatus.Reverted)
        {
            throw new BusinessRuleException("history.already_reverted", "This change has already been reverted.");
        }

        Status = FieldChangeStatus.Reverted;
        RevertedOn = now;
        RevertedByUserId = revertedByUserId;
    }
}
