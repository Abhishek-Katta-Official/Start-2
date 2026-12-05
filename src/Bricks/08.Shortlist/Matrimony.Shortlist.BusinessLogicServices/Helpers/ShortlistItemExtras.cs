using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed record ShortlistItemExtras(
    IReadOnlyDictionary<Guid, IReadOnlyList<ShortlistTag>> TagsByEntry,
    IReadOnlyDictionary<Guid, int> NoteCounts,
    IReadOnlyDictionary<Guid, int> ReminderCounts)
{
    public static readonly ShortlistItemExtras Empty = new(new Dictionary<Guid, IReadOnlyList<ShortlistTag>>(), new Dictionary<Guid, int>(), new Dictionary<Guid, int>());

    public IReadOnlyList<ShortlistTag> TagsFor(Guid entryId) => TagsByEntry.GetValueOrDefault(entryId) ?? [];
}
