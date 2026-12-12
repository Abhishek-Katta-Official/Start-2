using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Requests;

namespace Matrimony.Search.BusinessLogicServices.Mappers;

public static class SearchRunMapper
{
    public static SearchRun MapToRun(this ExecuteSearchRequest request, SearchContext context) =>
        new(context, SearchEnumParser.ParseMode(request.Mode), request.Filters.MapToFilters(request.IncludeUnknown), SearchEnumParser.ParseSort(request.Sort), SearchPagingRules.Normalize(request.Page, request.PageSize), ExcludesContacted: ContactedExclusionRules.Resolve(context, request.ExcludeContacted));

    public static SearchRun MapToRun(this SavedSearch savedSearch, SearchContext context, SearchPageRequest? page, SearchSource source = SearchSource.SavedSearch) =>
        new(context, savedSearch.Mode, savedSearch.Filters, savedSearch.Sort, SearchPagingRules.Normalize(page?.Page, page?.PageSize), source, savedSearch.Id, ContactedExclusionRules.Resolve(context, savedSearch.ExcludeContacted));
}
