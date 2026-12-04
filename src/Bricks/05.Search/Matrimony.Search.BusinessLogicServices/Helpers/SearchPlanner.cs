using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchPlanner(IMatchPreferenceSource preferences, SearchFeatureGuard features)
{
    public async Task<SearchPlan> PlanAsync(SearchRun run, IReadOnlyList<EffectiveSearchField> fields, CancellationToken cancellationToken)
    {
        var manual = run.Mode == SearchMode.Preference ? [] : SearchFilterNormalizer.NormalizeAll(run.Filters);
        SearchFilterValidation.EnsureValid(manual, fields);
        await features.EnsureAllowedAsync(run.Context, manual, cancellationToken);
        var preferred = run.Mode is SearchMode.Preference or SearchMode.Combined ? await PlanPreferencesAsync(run.Context, fields, cancellationToken) : SearchPlan.Empty;
        return Combine(preferred, manual);
    }

    private async Task<SearchPlan> PlanPreferencesAsync(SearchContext context, IReadOnlyList<EffectiveSearchField> fields, CancellationToken cancellationToken)
    {
        var preference = context.MemberUserId is { } memberUserId ? await preferences.FindAsync(memberUserId, cancellationToken) : null;
        if (preference is null) throw SearchErrors.PreferenceNotActive();
        var (usable, ignored) = SearchPlanRules.KeepUsable(PreferenceSearchFilters.Build(preference, context.MemberGender), fields);
        return new SearchPlan(usable, preference.VersionNumber, [.. ignored, .. PreferenceSearchFilters.ListUnsupported(preference)]);
    }

    private static SearchPlan Combine(SearchPlan preferred, IReadOnlyList<SearchFilter> manual)
    {
        IReadOnlyList<SearchFilter> filters = [.. preferred.Filters, .. manual];
        var issues = SearchContradictionRules.ListIssues(filters);
        return issues.Count > 0 ? throw SearchErrors.Rejected(issues) : preferred with { Filters = filters };
    }
}
