using Matrimony.Shortlist.Domain.Values;

namespace Matrimony.Shortlist.Domain.Rules;

public static class ShortlistFeatureRules
{
    public static ShortlistFeatureLimits EnsureNotesAllowed(this ShortlistFeatureLimits limits) =>
        limits.AllowNotes ? limits : throw ShortlistErrors.FeatureDisabled("Private notes");

    public static ShortlistFeatureLimits EnsureCustomTagsAllowed(this ShortlistFeatureLimits limits) =>
        limits.AllowCustomTags ? limits : throw ShortlistErrors.FeatureDisabled("Custom tags");

    public static ShortlistFeatureLimits EnsureComparisonAllowed(this ShortlistFeatureLimits limits) =>
        limits.AllowComparison ? limits : throw ShortlistErrors.FeatureDisabled("Comparisons");

    public static ShortlistFeatureLimits EnsureRemindersAllowed(this ShortlistFeatureLimits limits) =>
        limits.AllowReminders ? limits : throw ShortlistErrors.FeatureDisabled("Reminders");
}
