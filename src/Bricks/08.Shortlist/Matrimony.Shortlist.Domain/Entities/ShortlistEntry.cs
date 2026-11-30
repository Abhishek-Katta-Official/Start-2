using Matrimony.Shortlist.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistEntry : AuditableEntity
{
    private ShortlistEntry()
    {
    }

    public ShortlistEntryStatus Status { get; private set; }

    public static ShortlistEntry Create() => new()
    {
        Status = ShortlistEntryStatus.Pending
    };

    public void Activate() => Status = ShortlistEntryStatus.Active;

    public void Archive() => Status = ShortlistEntryStatus.Archived;
}
