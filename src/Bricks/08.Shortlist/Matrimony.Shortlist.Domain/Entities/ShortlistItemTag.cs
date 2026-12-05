using Matrimony.SharedKernel;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistItemTag : AuditableEntity
{
    private ShortlistItemTag()
    {
    }

    public Guid ShortlistEntryId { get; private set; }

    public Guid TagId { get; private set; }

    public Guid OwnerUserId { get; private set; }

    public Guid AssignedByUserId { get; private set; }

    public static ShortlistItemTag Create(ShortlistEntry entry, ShortlistTag tag, Guid assignedByUserId) =>
        new() { ShortlistEntryId = entry.Id, TagId = tag.Id, OwnerUserId = entry.OwnerUserId, AssignedByUserId = assignedByUserId };
}
