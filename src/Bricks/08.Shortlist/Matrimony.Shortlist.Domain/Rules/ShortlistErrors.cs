using Matrimony.SharedKernel;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistErrors
{
    public const string NotFoundCode = "shortlist.not_found";

    public const string ItemNotFoundCode = "shortlist.item_not_found";

    public const string DuplicateNameCode = "shortlist.duplicate_name";

    public const string ConcurrencyConflictCode = "shortlist.concurrent_change";

    public const string NotDiscoverableCode = "shortlist.profile_not_available";

    public static BusinessRuleException NotFound() => new(NotFoundCode, "This shortlist does not exist.");

    public static BusinessRuleException ItemNotFound() => new(ItemNotFoundCode, "This saved profile does not exist.");

    public static BusinessRuleException NoteNotFound() => new("shortlist.note_not_found", "This note does not exist.");

    public static BusinessRuleException TagNotFound() => new("shortlist.tag_not_found", "This tag does not exist.");

    public static BusinessRuleException ReminderNotFound() => new("shortlist.reminder_not_found", "This reminder does not exist.");

    public static BusinessRuleException NotDiscoverable() => new(NotDiscoverableCode, "This profile is not available.");

    public static BusinessRuleException ConcurrencyConflict() => new(ConcurrencyConflictCode, "Someone else changed this shortlist at the same time. Reload and try again.");

    public static BusinessRuleException FeatureDisabled(string feature) => new("shortlist.feature_disabled", $"{feature} are not available on this platform.");
}
