using Matrimony.Admin.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Admin.Domain.Entities;

public sealed class AuditEntry : Entity
{
    private AuditEntry()
    {
    }

    public AuditEntryStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static AuditEntry Create() => new()
    {
        Status = AuditEntryStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = AuditEntryStatus.Active;

    public void Archive() => Status = AuditEntryStatus.Archived;
}
