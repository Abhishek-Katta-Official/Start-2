namespace Matrimony.Interest.Domain.Rules;

public static class InterestAuditActions
{
    public const string ActedOnBehalf = "interest.acted_on_behalf";
    public const string Cancelled = "interest.cancelled";
    public const string HeldForReview = "interest.held_for_review";
    public const string Reviewed = "interest.reviewed";
    public const string Blocked = "interest.blocked";
    public const string ConnectionClosed = "interest.connection_closed";
    public const string ConnectionBlocked = "interest.connection_blocked";
    public const string PolicyDrafted = "interest.policy_drafted";
    public const string PolicyUpdated = "interest.policy_updated";
    public const string PolicyPublished = "interest.policy_published";
    public const string ReplyNudgeBypassed = "interest.reply_nudge_bypassed";
}
