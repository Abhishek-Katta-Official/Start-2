using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistItemSorting
{
    public static IEnumerable<ShortlistEntry> Sort(this IEnumerable<ShortlistEntry> entries, ShortlistItemSort sort) =>
        sort switch
        {
            ShortlistItemSort.RecentlyAdded => entries.OrderByDescending(entry => entry.CreatedOn),
            ShortlistItemSort.OldestAdded => entries.OrderBy(entry => entry.CreatedOn),
            ShortlistItemSort.RecentlyUpdated => entries.OrderByDescending(entry => entry.UpdatedOn ?? entry.CreatedOn),
            ShortlistItemSort.Priority => entries.OrderByDescending(entry => entry.Priority).ThenBy(entry => entry.DisplayOrder),
            _ => entries.OrderBy(entry => entry.DisplayOrder).ThenByDescending(entry => entry.CreatedOn),
        };
}
