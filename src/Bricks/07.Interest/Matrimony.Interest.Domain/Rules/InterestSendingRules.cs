using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestSendingRules
{
    public static void EnsureAllowed(InterestSendHistory history, InterestPolicySettings settings, DateTimeOffset now)
    {
        EnsureSendingEnabled(settings, history.HasPaidPlan);
        EnsureNotConnected(history.OpenConnection);
        EnsureReinterestAllowed(history.LatestSameDirection, settings, now);
        EnsureWithinPendingLimits(history.PendingOutgoing, history.PendingIncoming, settings);
        EnsureWithinDailyLimit(history.SentToday, settings.DailyLimitFor(history.HasPaidPlan), history.HasPaidPlan);
    }

    public static void EnsureSendingEnabled(InterestPolicySettings settings, bool hasPaidPlan)
    {
        if (!settings.AllowSendInterest) throw new BusinessRuleException("interest.sending_disabled", "Sending interests is turned off right now.");
        if (settings.RequireSubscription && !hasPaidPlan) throw new BusinessRuleException("interest.upgrade_required", "Sending interests needs a paid plan. Upgrade your plan to continue.");
    }

    public static void EnsureNotConnected(InterestConnection? connection)
    {
        if (connection is null) return;
        throw connection.Status == InterestConnectionStatus.Blocked
            ? InterestErrors.NotAvailable()
            : new BusinessRuleException("interest.already_accepted", "You are already connected with this member.");
    }

    public static void EnsureReinterestAllowed(InterestRequest? latest, InterestPolicySettings settings, DateTimeOffset now)
    {
        if (latest is null || InterestLifecycle.IsOpen(latest.Status)) return;
        if (!IsReinterestPermitted(latest.Status, settings)) throw ReinterestRefused(latest.Status);
        if (latest.ClosedOn is { } closedOn && closedOn.AddDays(settings.ReinterestCooldownDays) > now) throw CoolingOff(closedOn.AddDays(settings.ReinterestCooldownDays));
    }

    public static bool IsReinterestPermitted(InterestRequestStatus previous, InterestPolicySettings settings) =>
        previous switch
        {
            InterestRequestStatus.Declined => settings.AllowReinterestAfterDecline,
            InterestRequestStatus.Withdrawn => settings.AllowReinterestAfterWithdrawal,
            InterestRequestStatus.Expired => settings.AllowReinterestAfterExpiry,
            InterestRequestStatus.Blocked => false,
            _ => true,
        };

    public static void EnsureWithinPendingLimits(int pendingOutgoing, int pendingIncoming, InterestPolicySettings settings)
    {
        if (pendingOutgoing >= settings.MaximumPendingOutgoing) throw new BusinessRuleException("interest.pending_limit", $"You have {pendingOutgoing} interests waiting for a reply. Withdraw some or wait for replies before sending more.");
        if (pendingIncoming >= settings.MaximumPendingIncoming) throw new BusinessRuleException("interest.recipient_busy", "This member is not accepting new interests right now. Try again later.");
    }

    public static void EnsureWithinDailyLimit(int sentToday, int dailyLimit, bool hasPaidPlan)
    {
        if (sentToday < dailyLimit) return;
        throw new BusinessRuleException(
            hasPaidPlan ? "interest.daily_limit" : "interest.upgrade_required",
            hasPaidPlan ? $"You reached today's limit of {dailyLimit} sent interests. Try again tomorrow." : $"You reached the free plan's daily limit of {dailyLimit} sent interests. Upgrade your plan to send more.");
    }

    private static BusinessRuleException ReinterestRefused(InterestRequestStatus previous) =>
        previous == InterestRequestStatus.Blocked
            ? InterestErrors.NotAvailable()
            : new BusinessRuleException("interest.reinterest_not_allowed", previous == InterestRequestStatus.Declined
                ? "This member declined your earlier interest, so you can't send another. They can still send you one."
                : "You can't send another interest to this member.");

    private static BusinessRuleException CoolingOff(DateTimeOffset allowedFrom) =>
        new("interest.cooling_off", $"You can send another interest to this member after {allowedFrom:d MMM yyyy}.");
}
