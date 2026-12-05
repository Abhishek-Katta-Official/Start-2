using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistActivity : AuditableEntity
{
    public const int DetailMaxLength = 200;

    private ShortlistActivity()
    {
    }

    public Guid ShortlistId { get; private set; }

    public Guid? ShortlistEntryId { get; private set; }

    public Guid OwnerUserId { get; private set; }

    public Guid ActorUserId { get; private set; }

    public ShortlistActivityAction Action { get; private set; }

    public string? Detail { get; private set; }

    public DateTimeOffset OccurredOn { get; private set; }

    public static ShortlistActivity Record(ShortlistActivityRecord record, DateTimeOffset now) =>
        new()
        {
            ShortlistId = record.ShortlistId,
            ShortlistEntryId = record.ShortlistEntryId,
            OwnerUserId = record.OwnerUserId,
            ActorUserId = record.ActorUserId,
            Action = record.Action,
            Detail = record.Detail is { Length: > DetailMaxLength } detail ? detail[..DetailMaxLength] : record.Detail,
            OccurredOn = now,
        };
}
