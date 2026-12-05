using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Rules;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistNote : AuditableEntity
{
    private ShortlistNote()
    {
    }

    public Guid ShortlistEntryId { get; private set; }

    public Guid OwnerUserId { get; private set; }

    public Guid AuthorUserId { get; private set; }

    public string Text { get; private set; } = string.Empty;

    public DateTimeOffset WrittenOn { get; private set; }

    public DateTimeOffset? EditedOn { get; private set; }

    public static ShortlistNote Create(ShortlistEntry entry, Guid authorUserId, string? text, int maxLength, DateTimeOffset now) =>
        new()
        {
            ShortlistEntryId = entry.Id,
            OwnerUserId = entry.OwnerUserId,
            AuthorUserId = authorUserId,
            Text = ShortlistNoteRules.NormalizeText(text, maxLength),
            WrittenOn = now,
        };

    public void Edit(string? text, int maxLength, DateTimeOffset now) =>
        (Text, EditedOn) = (ShortlistNoteRules.NormalizeText(text, maxLength), now);
}
