using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.BusinessLogicServices.Mappers;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class CandidateSearchService(SearchContextResolver contexts, SearchFieldResolver fieldResolver, SearchFeatureGuard features, SearchOptionsReader options, SearchPermissionGuard permissions, SearchRunner runner) : ICandidateSearchService
{
    public async Task<IReadOnlyList<SearchFieldResponse>> ListFiltersAsync(SearchTarget target, CancellationToken cancellationToken)
    {
        var context = await contexts.ResolveAsync(target, cancellationToken);
        var fields = await fieldResolver.ReadForContextAsync(context, cancellationToken);
        return fields.Where(field => field.IsVisible).MapToResponses(await features.CanUseAdvancedAsync(context, cancellationToken), SearchGenderRules.FindSystemFilter(context));
    }

    public async Task<SearchFieldOptionsResponse> ListOptionsAsync(SearchTarget target, string fieldCode, CancellationToken cancellationToken)
    {
        var context = await contexts.ResolveAsync(target, cancellationToken);
        var field = SearchFilterValidation.Find(await fieldResolver.ReadForContextAsync(context, cancellationToken), fieldCode ?? string.Empty)
            ?? throw new BusinessRuleException(SearchErrors.InvalidFilter, $"{fieldCode} is not a search field.");
        return new SearchFieldOptionsResponse(field.Code, await options.ListAsync(field, cancellationToken), field.Definition.HasFixedOptions);
    }

    public async Task<SearchValidationResponse> ValidateAsync(SearchTarget target, ExecuteSearchRequest request, CancellationToken cancellationToken)
    {
        var context = await contexts.ResolveAsync(target, cancellationToken);
        var filters = SearchFilterNormalizer.NormalizeAll(request.Filters.MapToFilters(request.IncludeUnknown));
        var fields = await fieldResolver.ReadForContextAsync(context, cancellationToken);
        IReadOnlyList<SearchIssue> issues = [.. SearchGenderRules.ListIssues(filters, SearchGenderRules.RequireSystemFilter(context)), .. SearchFilterValidation.ListIssues(filters, fields), .. SearchContradictionRules.ListIssues(filters)];
        return issues.MapToValidation(filters);
    }

    public async Task<SearchResultResponse> ExecuteAsync(SearchTarget target, ExecuteSearchRequest request, CancellationToken cancellationToken)
    {
        var context = await contexts.ResolveAsync(target, cancellationToken);
        await permissions.EnsureAsync(context, SearchPermissions.ViewResults, cancellationToken);
        return await runner.RunAsync(request.MapToRun(context), cancellationToken);
    }
}
