using Matrimony.Search.Domain.Enums;

namespace Matrimony.Search.Domain.Values;

public sealed record SearchRun(SearchContext Context, SearchMode Mode, IReadOnlyList<SearchFilter> Filters, SearchSort Sort, SearchPaging Paging, SearchSource Source = SearchSource.Manual, Guid? SavedSearchId = null, bool ExcludesContacted = false);
