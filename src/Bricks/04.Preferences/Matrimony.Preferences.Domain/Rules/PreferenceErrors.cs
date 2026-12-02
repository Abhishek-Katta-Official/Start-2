using Matrimony.Preferences.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Rules;

public static class PreferenceErrors
{
    public static BusinessRuleException NotFound() => new("preferences.not_found", "Partner preferences not found.");

    public static BusinessRuleException AlreadyExists() =>
        new("preferences.already_exists", "This member already has a primary preference set. Update it instead of creating another.");

    public static BusinessRuleException ConcurrentChange() =>
        new("preferences.concurrent_change", "Someone else changed these preferences. Reload them and try again.");

    public static BusinessRuleException Forbidden() => new("preferences.forbidden", "You are not allowed to do this for these preferences.");

    public static BusinessRuleException InvalidCriteria(IReadOnlyList<string> details) =>
        new("preferences.invalid_criteria", "Some criteria are not valid. Correct them and save again.", details);

    public static BusinessRuleException CannotActivate(IReadOnlyList<string> details) =>
        new("preferences.cannot_activate", "These preferences can't be activated yet. Fix the listed problems first.", details);

    public static BusinessRuleException InvalidTransition(PreferenceLifecycleAction action, PreferenceSetStatus status) =>
        new("preferences.invalid_transition", $"{status} preferences cannot be {Describe(action)}.");

    public static BusinessRuleException ConfirmationRequired(IReadOnlyList<string> fieldCodes) =>
        new("preferences.confirmation_required", "These changes exclude more candidates. Confirm them to activate.", fieldCodes);

    public static BusinessRuleException NonNegotiable(IReadOnlyList<string> fieldCodes) =>
        new("preferences.non_negotiable", "Only the member or their family can change criteria they marked as not negotiable.", fieldCodes);

    public static BusinessRuleException ProfileRequired() =>
        new("preferences.profile_required", "Create the matrimonial profile before setting partner preferences.");

    public static BusinessRuleException MemberIneligible(string status) =>
        new("preferences.member_ineligible", $"Preferences can't be changed or activated while the member is {status}.");

    public static BusinessRuleException EndDatePassed() =>
        new("preferences.end_date_passed", "The end date has passed. Change or clear it before activating again.");

    public static BusinessRuleException InvalidSettings(string message) => new("preferences.invalid_settings", message);

    public static BusinessRuleException VersionNotFound() => new("preferences.version_not_found", "That preference version does not exist.");

    public static BusinessRuleException TemplateNotFound() => new("preferences.template_not_found", "That preference template does not exist or is not available to this member.");

    public static BusinessRuleException ConfigurationRejected(IReadOnlyList<string> details) =>
        new("preferences.configuration_rejected", "The configuration breaks a rule set at a higher level.", details);

    public static BusinessRuleException ScopeRequired() => new("preferences.configuration_rejected", "Choose the bureau or branch to configure.");

    private static string Describe(PreferenceLifecycleAction action) => action switch
    {
        PreferenceLifecycleAction.Activate => "activated",
        PreferenceLifecycleAction.Pause => "paused",
        PreferenceLifecycleAction.Archive => "archived",
        PreferenceLifecycleAction.Restore => "restored",
        PreferenceLifecycleAction.Expire => "expired",
        PreferenceLifecycleAction.Confirm => "confirmed",
        _ => "edited",
    };
}
