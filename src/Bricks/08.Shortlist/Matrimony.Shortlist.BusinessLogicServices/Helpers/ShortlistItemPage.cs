using Matrimony.Shortlist.Domain.Entities;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed record ShortlistItemPage(IReadOnlyList<ShortlistEntry> Items, int TotalCount, int Page, int PageSize);
