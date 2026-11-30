namespace Matrimony.SharedKernel;

public abstract class AuditableEntity : Entity, IAuditable, ISoftDeletable
{
    public DateTimeOffset CreatedOn { get; private set; }

    public string? CreatedBy { get; private set; }

    public DateTimeOffset? UpdatedOn { get; private set; }

    public string? UpdatedBy { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTimeOffset? DeletedOn { get; private set; }

    public string? DeletedBy { get; private set; }
}
