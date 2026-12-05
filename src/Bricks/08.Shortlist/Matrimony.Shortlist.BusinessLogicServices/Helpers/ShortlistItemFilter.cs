using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Enums;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.DTOs.Requests;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public static class ShortlistItemFilter
{
    public const int DefaultPageSize = 50;

    public const int MaximumPageSize = 100;

    public static ShortlistItemPage Apply(IReadOnlyList<ShortlistEntry> entries, ShortlistItemExtras extras, ShortlistItemQuery? query)
    {
        var priority = ShortlistValueParser.ParseOptional<ShortlistPriority>(query?.Priority);
        var status = ShortlistValueParser.ParseOptional<ShortlistReviewStatus>(query?.ReviewStatus);
        var matching = entries
            .Where(entry => priority is null || entry.Priority == priority)
            .Where(entry => status is null || entry.ReviewStatus == status)
            .Where(entry => query?.TagId is not { } tagId || extras.TagsFor(entry.Id).Any(tag => tag.Id == tagId))
            .Sort(ShortlistValueParser.Parse(query?.Sort, ShortlistItemSort.Custom))
            .ToList();
        return Paginate(matching, Math.Max(1, query?.Page ?? 1), Math.Clamp(query?.PageSize ?? DefaultPageSize, 1, MaximumPageSize));
    }

    private static ShortlistItemPage Paginate(IReadOnlyList<ShortlistEntry> matching, int page, int pageSize) =>
        new(matching.Skip((page - 1) * pageSize).Take(pageSize).ToList(), matching.Count, page, pageSize);
}
