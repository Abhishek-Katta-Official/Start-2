using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestReplyNudgeRules
{
    public const int DefaultThreshold = 10;
    public const int DefaultAfterDays = 3;
    public const int MaximumThreshold = 500;
    public const int MaximumAfterDays = 30;

    public static readonly IReadOnlyList<InterestRequestStatus> AwaitingReceiverStatuses = [InterestRequestStatus.Pending, InterestRequestStatus.ResponseReceived];

    public static bool IsAwaitingReceiver(InterestRequestStatus status) => AwaitingReceiverStatuses.Contains(status);

    public static DateTimeOffset OverdueBefore(InterestPolicySettings settings, DateTimeOffset now) => now.AddDays(-settings.ReplyNudgeAfterDays);

    public static bool IsOverdue(DateTimeOffset sentOn, InterestPolicySettings settings, DateTimeOffset now) => sentOn < OverdueBefore(settings, now);

    public static bool IsSendingPaused(int overdueCount, InterestPolicySettings settings) =>
        settings.ReplyNudgeThreshold > 0 && overdueCount >= settings.ReplyNudgeThreshold;

    public static bool Bypasses(InterestSource source) => source is InterestSource.Matchmaker or InterestSource.Admin;

    public static InterestReplyNudgeDecision Decide(int overdueCount, InterestPolicySettings settings, InterestSource source) =>
        !IsSendingPaused(overdueCount, settings)
            ? InterestReplyNudgeDecision.Allowed
            : Bypasses(source) ? InterestReplyNudgeDecision.Bypassed : throw ReplyPending(overdueCount, settings);

    public static InterestAuditEntry DescribeBypass(int overdueCount, InterestPolicySettings settings, InterestSource source) =>
        new(InterestAuditActions.ReplyNudgeBypassed, Metadata: $"overdueCount={overdueCount};threshold={settings.ReplyNudgeThreshold};afterDays={settings.ReplyNudgeAfterDays};source={source}");

    public static int NarrowThreshold(int parent, int child) =>
        parent == 0 ? child : child == 0 ? parent : Math.Min(parent, child);

    public static bool Loosens(InterestPolicySettings parent, InterestPolicySettings child) =>
        NarrowThreshold(parent.ReplyNudgeThreshold, child.ReplyNudgeThreshold) != child.ReplyNudgeThreshold
        || child.ReplyNudgeAfterDays > parent.ReplyNudgeAfterDays;

    private static BusinessRuleException ReplyPending(int overdueCount, InterestPolicySettings settings) =>
        new(
            "interest.reply_pending",
            $"Reply to your waiting interests first ({overdueCount} waiting more than {settings.ReplyNudgeAfterDays} days). You can send new interests once fewer than {settings.ReplyNudgeThreshold} are overdue.",
            [$"overdueCount={overdueCount}", $"threshold={settings.ReplyNudgeThreshold}", $"afterDays={settings.ReplyNudgeAfterDays}"]);
}
