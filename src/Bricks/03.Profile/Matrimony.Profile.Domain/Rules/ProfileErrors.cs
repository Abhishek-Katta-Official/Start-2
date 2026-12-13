using Matrimony.Profile.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileErrors
{
    public static BusinessRuleException InvalidField(string fieldCode, string message) =>
        new("profile.invalid_fields", message, [$"{fieldCode}: {message}"]);

    public static BusinessRuleException InvalidFields(IReadOnlyList<string> details) =>
        new("profile.invalid_fields", "Some fields are not valid. Correct them and save again.", details);

    public static BusinessRuleException NotFound() => new("profile.not_found", "Profile not found.");

    public static BusinessRuleException AlreadyExists() => new("profile.already_exists", "This member already has a profile. Update it instead of creating another.");

    public const string ConflictCode = "profile.conflict";

    public static BusinessRuleException Conflict() => new(ConflictCode, "This change conflicts with another record. Reload and try again.");

    public static bool IsConflict(BusinessRuleException exception) => exception.Code == ConflictCode;

    public static BusinessRuleException ConcurrentChange() => new("profile.concurrent_change", "Someone else changed this profile. Reload it and try again.");

    public static BusinessRuleException Forbidden() => new("profile.forbidden", "You are not allowed to do this for this profile.");

    public static BusinessRuleException InvalidTransition(string action, MemberProfileStatus status) =>
        new("profile.invalid_transition", $"A {status} profile cannot be {action}.");

    public static BusinessRuleException ReviewRequired() =>
        new("profile.review_required", "Important details changed since the profile was approved. Submit it for review before publishing.");

    public static BusinessRuleException Incomplete(IReadOnlyList<string> missingFields) =>
        new("profile.incomplete", "Complete the mandatory fields first.", missingFields);

    public static BusinessRuleException InvalidUpload(string message) => new("profile.invalid_upload", message);

    public static BusinessRuleException MediaNotFound() => new("profile.media_not_found", "Photo or document not found.");

    public static BusinessRuleException ConfigurationRejected(string message) => new("profile.configuration_rejected", message);

    public static BusinessRuleException PhotoRequestUnavailable() =>
        new("profile.photo_request_unavailable", "Photos cannot be requested from this profile right now.");

    public static BusinessRuleException PhotoRequestNotFound() => new("profile.photo_request_not_found", "Photo request not found.");

    public static BusinessRuleException PhotoRequestCooldown(DateTimeOffset nextAllowedOn) =>
        new("profile.photo_request_cooldown", $"You can ask again after {nextAllowedOn:d MMM yyyy}.", [$"nextAllowedOn: {nextAllowedOn:O}"]);

    public static BusinessRuleException PhotoRequestLimit() =>
        new("profile.photo_request_limit", $"You can send at most {PhotoAccessRequestPolicy.DailyLimit} photo requests a day. Try again tomorrow.");

    public static BusinessRuleException PhotoRequestInvalidTransition(PhotoAccessRequestStatus from, PhotoAccessRequestStatus to) =>
        new("profile.photo_request_invalid_transition", $"A {from} photo request cannot become {to}.");
}
