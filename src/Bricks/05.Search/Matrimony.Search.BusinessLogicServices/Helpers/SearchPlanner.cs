using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Matching;
using Microsoft.Extensions.Logging;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchPlanner(IMatchPreferenceSource preferences, SearchFeatureGuard features, ILogger<SearchPlanner> logger)
{
    public async Task<SearchPlan> PlanAsync(SearchRun run, IReadOnlyList<EffectiveSearchField> fields, CancellationToken cancellationToken)
    {
        var system = SearchGenderRules.RequireSystemFilter(run.Context);
        var manual = LockGender(run, system);
        SearchFilterValidation.EnsureValid(manual, fields);
        await features.EnsureAllowedAsync(run.Context, manual, cancellationToken);
        var preferred = run.Mode is SearchMode.Preference or SearchMode.Combined ? await PlanPreferencesAsync(run.Context, fields, cancellationToken) : SearchPlan.Empty;
        return Combine(preferred, system, manual);
    }

    private IReadOnlyList<SearchFilter> LockGender(SearchRun run, SearchFilter? system)
    {
        var manual = run.Mode == SearchMode.Preference ? [] : SearchFilterNormalizer.NormalizeAll(run.Filters);
        var contradicting = SearchGenderRules.ListIssues(manual, system);
        if (contradicting.Count > 0 && SearchGenderRules.DropsContradicting(run.Source)) logger.LogInformation("Saved search {SavedSearchId} ran without its gender filter, which contradicts the member's profile.", run.SavedSearchId);
        return SearchGenderRules.Lock(manual, system, SearchGenderRules.DropsContradicting(run.Source));
    }

    private async Task<SearchPlan> PlanPreferencesAsync(SearchContext context, IReadOnlyList<EffectiveSearchField> fields, CancellationToken cancellationToken)
    {
        var preference = context.MemberUserId is { } memberUserId ? await preferences.FindAsync(memberUserId, cancellationToken) : null;
        if (preference is null) throw SearchErrors.PreferenceNotActive();
        var (usable, ignored) = SearchPlanRules.KeepUsable(PreferenceSearchFilters.Build(preference), fields);
        return new SearchPlan(usable, preference.VersionNumber, [.. ignored, .. PreferenceSearchFilters.ListUnsupported(preference)]);
    }

    private static SearchPlan Combine(SearchPlan preferred, SearchFilter? system, IReadOnlyList<SearchFilter> manual)
    {
        var filters = SearchGenderRules.Prepend(system, [.. preferred.Filters, .. manual]);
        var issues = SearchContradictionRules.ListIssues(filters);
        return issues.Count > 0 ? throw SearchErrors.Rejected(issues) : preferred with { Filters = filters };
    }
}
