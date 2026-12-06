using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Rules;

public static class ModerationActionRules
{
    public const int MaximumTemporaryDays = 90;

    public static RestrictionType? RestrictionFor(ModerationActionType action) =>
        action switch
        {
            ModerationActionType.ProfileHide => RestrictionType.ProfileHide,
            ModerationActionType.DiscoveryLimit => RestrictionType.DiscoveryLimit,
            ModerationActionType.InterestLimit => RestrictionType.InterestLimit,
            ModerationActionType.ChatSuspend => RestrictionType.ChatSuspend,
            ModerationActionType.AccountReview => RestrictionType.AccountReview,
            ModerationActionType.TemporarySuspension => RestrictionType.TemporarySuspension,
            ModerationActionType.PermanentRestriction => RestrictionType.PermanentRestriction,
            _ => null,
        };

    public static void EnsureCanTake(ModerationActionType action, SafetySeverity severity, int? durationDays, string? reasonCode)
    {
        if (string.IsNullOrWhiteSpace(reasonCode)) throw PrivacySafetyErrors.Invalid("reason_required", "Choose a resolution reason.");
        if (action == ModerationActionType.PermanentRestriction && severity < SafetySeverity.High) throw PrivacySafetyErrors.Invalid("insufficient_evidence", "A permanent restriction needs a high-severity case.");
        EnsureDuration(action, durationDays);
    }

    public static void EnsureDuration(ModerationActionType action, int? durationDays)
    {
        if (action == ModerationActionType.TemporarySuspension && durationDays is not (>= 1 and <= MaximumTemporaryDays)) throw PrivacySafetyErrors.Invalid("invalid_duration", $"A temporary suspension lasts 1 to {MaximumTemporaryDays} days.");
        if (durationDays is < 1 or > MaximumTemporaryDays) throw PrivacySafetyErrors.Invalid("invalid_duration", $"A restriction lasts 1 to {MaximumTemporaryDays} days or has no end.");
    }

    public static int? DurationFor(ModerationActionType action, int? durationDays) => action == ModerationActionType.PermanentRestriction ? null : durationDays;
}
