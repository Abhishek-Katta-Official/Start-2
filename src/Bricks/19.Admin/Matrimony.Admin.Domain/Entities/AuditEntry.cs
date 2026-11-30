using Matrimony.Admin.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Admin.Domain.Entities;

public sealed class AuditEntry : AuditableEntity
{
    private AuditEntry()
    {
    }

    public AuditEntryStatus Status { get; private set; }

    public static AuditEntry Create() => new()
    {
        Status = AuditEntryStatus.Pending
    };

    public void Activate() => Status = AuditEntryStatus.Active;

    public void Archive() => Status = AuditEntryStatus.Archived;
}
