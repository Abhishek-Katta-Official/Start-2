using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;

namespace Matrimony.PrivacySafety.Domain.Rules;

public static class SafetyRestrictionRules
{
    public const int MaximumAppealLength = 2000;

    private static readonly IReadOnlySet<RestrictionType> HighImpact = new HashSet<RestrictionType> { RestrictionType.TemporarySuspension, RestrictionType.PermanentRestriction };

    public static bool RequiresApproval(RestrictionType type) => HighImpact.Contains(type);

    public static void EnsureCanReview(SafetyRestriction restriction, Guid reviewerUserId)
    {
        if (restriction.Status != RestrictionStatus.PendingApproval) throw PrivacySafetyErrors.InvalidTransition(restriction.Status.ToString(), "reviewed");
        if (restriction.IssuedByUserId == reviewerUserId) throw PrivacySafetyErrors.Invalid("second_reviewer_required", "Another moderator must approve a high-impact restriction.");
    }

    public static void EnsureCanAppeal(SafetyRestriction restriction, string statement)
    {
        if (restriction.Status != RestrictionStatus.Active || restriction.AppealStatus != AppealStatus.None) throw PrivacySafetyErrors.Invalid("appeal_not_allowed", "This restriction can't be appealed.");
        if (string.IsNullOrWhiteSpace(statement) || statement.Length > MaximumAppealLength) throw PrivacySafetyErrors.Invalid("invalid_appeal", $"Explain your appeal in at most {MaximumAppealLength} characters.");
    }

    public static void EnsureCanDecideAppeal(SafetyRestriction restriction, Guid reviewerUserId, string reason)
    {
        if (restriction.AppealStatus != AppealStatus.Submitted) throw PrivacySafetyErrors.Invalid("appeal_not_open", "There is no open appeal for this restriction.");
        if (restriction.IssuedByUserId == reviewerUserId) throw PrivacySafetyErrors.Invalid("independent_reviewer_required", "An appeal must be decided by someone who did not issue the restriction.");
        if (string.IsNullOrWhiteSpace(reason)) throw PrivacySafetyErrors.Invalid("reason_required", "Give a reason for the appeal decision.");
    }
}
