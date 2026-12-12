using Matrimony.Search.BusinessLogicServices.Mappers;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Requests;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SavedSearchDefinitionReader(SearchFieldResolver fieldResolver, SearchFeatureGuard features)
{
    public async Task<SavedSearchDefinition> ReadAsync(SearchContext context, SavedSearchRequest request, CancellationToken cancellationToken)
    {
        var mode = SearchEnumParser.ParseMode(request.Mode);
        IReadOnlyList<SearchFilter> filters = mode == SearchMode.Preference ? [] : SearchGenderRules.Lock(SearchFilterNormalizer.NormalizeAll(request.Filters.MapToFilters(request.IncludeUnknown)), SearchGenderRules.RequireSystemFilter(context), false);
        SearchFilterValidation.EnsureValid(filters, await fieldResolver.ReadForContextAsync(context, cancellationToken));
        await features.EnsureAllowedAsync(context, filters, cancellationToken);
        return request.MapToDefinition(filters, ContactedExclusionRules.Resolve(context, request.ExcludeContacted));
    }
}
