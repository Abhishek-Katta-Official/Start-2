using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Domain.Rules;

public static class SavedSearchRules
{
    public const int MaximumPerMember = 20;

    public const int MaximumNameLength = 100;

    public const int MaximumDescriptionLength = 500;

    public const int MaximumFilters = 40;

    public const int MaximumKnownCandidates = 500;

    public static void EnsureValid(SavedSearchDefinition definition)
    {
        if (string.IsNullOrWhiteSpace(definition.Name) || definition.Name.Trim().Length > MaximumNameLength) throw SearchErrors.InvalidSavedSearch($"Give the search a name of at most {MaximumNameLength} characters.");
        if (definition.Description?.Length > MaximumDescriptionLength) throw SearchErrors.InvalidSavedSearch($"The description can be at most {MaximumDescriptionLength} characters.");
        if (definition.Filters.Count > MaximumFilters) throw SearchErrors.InvalidSavedSearch($"A saved search can have at most {MaximumFilters} filters.");
    }

    public static SavedSearchStatus RequireTransition(SavedSearchStatus current, SavedSearchStatus target) =>
        current == SavedSearchStatus.Archived ? throw SearchErrors.InvalidSavedSearch("Archived searches cannot be paused or resumed.") : target;

    public static bool IsDueForAlert(AlertFrequency frequency, DateTimeOffset? lastAlertedOn, DateTimeOffset now) => frequency switch
    {
        AlertFrequency.Daily => lastAlertedOn is null || now - lastAlertedOn.Value >= TimeSpan.FromHours(20),
        AlertFrequency.Weekly => lastAlertedOn is null || now - lastAlertedOn.Value >= TimeSpan.FromDays(6.5),
        _ => false,
    };
}
