using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Mappers;

public static class SearchFilterMapper
{
    public static IReadOnlyList<SearchFilter> MapToFilters(this IReadOnlyList<SearchFilterRequest>? requests, bool? includeUnknown) =>
        (requests ?? []).Select(request => request.MapToFilter(includeUnknown ?? false)).ToList();

    public static SearchFilter MapToFilter(this SearchFilterRequest request, bool includeUnknownByDefault) =>
        new(
            request.FieldCode?.Trim().ToUpperInvariant() ?? string.Empty,
            SearchEnumParser.ParseOperator(request.Operator, SearchFieldCatalogue.Find(request.FieldCode)?.DefaultOperator ?? Domain.Enums.SearchOperator.In),
            request.Values ?? [],
            request.From,
            request.To,
            request.IncludeUnknown ?? includeUnknownByDefault);

    public static IReadOnlyList<SearchFilterResponse> MapToResponses(this IEnumerable<SearchFilter> filters) =>
        filters.Select(MapToResponse).ToList();

    public static SearchFilterResponse MapToResponse(this SearchFilter filter) =>
        new(
            filter.FieldCode,
            SearchFieldCatalogue.Find(filter.FieldCode)?.Label ?? filter.FieldCode,
            filter.Operator.ToString(),
            filter.Values,
            filter.From,
            filter.To,
            filter.IncludeUnknown,
            SearchFilterFormatter.Describe(filter, SearchFieldCatalogue.Find(filter.FieldCode)),
            filter.IsSystem);
}
