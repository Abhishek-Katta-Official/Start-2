using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Search.Domain.Rules;

public static class SearchErrors
{
    public const string InvalidFilter = "search.invalid_filter";
    public const string InvalidOperator = "search.invalid_operator";
    public const string InvalidValue = "search.invalid_value";
    public const string InvalidRange = "search.invalid_range";
    public const string FieldDisabled = "search.field_disabled";
    public const string ContradictoryFilters = "search.contradictory_filters";
    public const string GenderLocked = "search.gender_locked";
    public const string GenderRequired = "search.gender_required";
    public const string ConcurrentChange = "search.concurrent_change";

    public static BusinessRuleException Rejected(IReadOnlyList<SearchIssue> issues) =>
        new(issues[0].Code, "Some search filters can't be used. Correct them and search again.", issues.Select(issue => issue.Describe()).ToList());

    public static BusinessRuleException Forbidden() => new("search.forbidden", "You are not allowed to search for this member.");

    public static BusinessRuleException UpgradeRequired(IReadOnlyList<string> fieldCodes) =>
        new("search.upgrade_required", "These filters need the Basic plan or higher.", fieldCodes);

    public static BusinessRuleException PreferenceNotActive() =>
        new("search.preference_not_active", "There are no active partner preferences to search with. Activate your preferences first.");

    public static BusinessRuleException ProfileNotPublished() =>
        new("search.profile_not_published", "Your profile must be verified and published before you can search.");

    public static BusinessRuleException ResultWindowExceeded(int maximum) =>
        new(InvalidRange, $"Only the first {maximum} results can be browsed. Add filters to narrow the search.");

    public static BusinessRuleException GenderLockedFor(string fixedGender) =>
        new(GenderLocked, $"Search shows {fixedGender} profiles, based on your profile. Remove the gender filter and search again.", [SearchFieldCodes.Gender]);

    public static BusinessRuleException GenderMissing() =>
        new(GenderRequired, "Add your gender to your profile to search.");

    public static BusinessRuleException ChangedConcurrently() => new(ConcurrentChange, "This was changed at the same time. Reload it and try again.");

    public static BusinessRuleException Timeout() => new("search.timeout", "The search took too long. Add filters to narrow it and try again.");

    public static BusinessRuleException SavedSearchNotFound() => new("search.saved_not_found", "That saved search does not exist.");

    public static BusinessRuleException SavedSearchLimit(int maximum) => new("search.saved_limit", $"You can keep at most {maximum} saved searches. Archive one first.");

    public static BusinessRuleException InvalidSavedSearch(string message) => new("search.invalid_saved_search", message);

    public static BusinessRuleException HistoryNotFound() => new("search.history_not_found", "That search history entry does not exist.");

    public static BusinessRuleException ConfigurationRejected(IReadOnlyList<string> details) =>
        new("search.configuration_rejected", "The search configuration breaks a rule set at a higher level.", details);

    public static BusinessRuleException ScopeRequired() => new("search.configuration_rejected", "Choose the bureau or branch to configure.");
}
