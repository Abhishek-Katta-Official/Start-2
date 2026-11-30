using Matrimony.Shortlist.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistEntry : Entity
{
    private ShortlistEntry()
    {
    }

    public ShortlistEntryStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static ShortlistEntry Create() => new()
    {
        Status = ShortlistEntryStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = ShortlistEntryStatus.Active;

    public void Archive() => Status = ShortlistEntryStatus.Archived;
}
