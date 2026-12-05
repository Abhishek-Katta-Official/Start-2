using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistItemExtrasReader(IShortlistNoteRepository notes, IShortlistItemTagRepository itemTags, IShortlistTagRepository tags, IShortlistReminderRepository reminders)
{
    public async Task<ShortlistItemExtras> ReadAsync(Guid ownerUserId, IReadOnlyCollection<Guid> entryIds, CancellationToken cancellationToken)
    {
        var ownedTags = (await tags.ListForOwnerAsync(ownerUserId, cancellationToken)).ToDictionary(tag => tag.Id);
        var assignments = await itemTags.ListForEntriesAsync(entryIds, cancellationToken);
        return new ShortlistItemExtras(
            GroupTags(assignments, ownedTags),
            await notes.CountByEntryAsync(entryIds, cancellationToken),
            await reminders.CountOpenByEntryAsync(entryIds, cancellationToken));
    }

    private static IReadOnlyDictionary<Guid, IReadOnlyList<ShortlistTag>> GroupTags(IReadOnlyList<ShortlistItemTag> assignments, IReadOnlyDictionary<Guid, ShortlistTag> ownedTags) =>
        assignments
            .Where(assignment => ownedTags.ContainsKey(assignment.TagId))
            .GroupBy(assignment => assignment.ShortlistEntryId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<ShortlistTag>)group.Select(assignment => ownedTags[assignment.TagId]).OrderBy(tag => tag.Name).ToList());
}
