using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchFeatureGuard(IFeatureGate featureGate)
{
    public async Task EnsureAllowedAsync(SearchContext context, IReadOnlyList<SearchFilter> manualFilters, CancellationToken cancellationToken)
    {
        var advanced = ListAdvancedFieldCodes(manualFilters);
        if (advanced.Count > 0 && !await CanUseAdvancedAsync(context, cancellationToken)) throw SearchErrors.UpgradeRequired(advanced);
    }

    public async Task<bool> CanUseAdvancedAsync(SearchContext context, CancellationToken cancellationToken) =>
        context.IsStaffActor || context.MemberUserId is not { } memberUserId || await featureGate.IsEnabledAsync(memberUserId, FeatureCodes.AdvancedSearch, cancellationToken);

    private static IReadOnlyList<string> ListAdvancedFieldCodes(IReadOnlyList<SearchFilter> filters) =>
        filters.Where(filter => SearchFieldCatalogue.Find(filter.FieldCode)?.IsAdvanced == true).Select(filter => filter.FieldCode).Distinct().ToList();
}
