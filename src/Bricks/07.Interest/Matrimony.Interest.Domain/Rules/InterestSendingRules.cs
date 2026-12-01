using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestSendingRules
{
    public static void EnsureNoOpenInterest(InterestRequest? open, Guid senderUserId)
    {
        if (open is null)
        {
            return;
        }
        throw open.Status == InterestRequestStatus.Accepted
            ? new BusinessRuleException("interest.already_connected", "You are already connected with this member.")
            : open.SenderUserId == senderUserId
                ? new BusinessRuleException("interest.already_sent", "You already sent an interest to this member. Wait for their reply or withdraw it.")
                : new BusinessRuleException("interest.awaiting_your_reply", "This member already sent you an interest. Accept it from your Interests inbox.");
    }

    public static void EnsureCoolingOffPassed(DateTimeOffset? declinedOn, int coolingOffDays, DateTimeOffset now)
    {
        if (declinedOn is { } declined && declined.AddDays(coolingOffDays) > now)
        {
            throw new BusinessRuleException("interest.cooling_off", $"This member declined your interest. You can send another after {declined.AddDays(coolingOffDays):d MMM yyyy}.");
        }
    }

    public static void EnsureWithinDailyLimit(int sentToday, int dailyLimit, bool hasPaidPlan)
    {
        if (sentToday >= dailyLimit)
        {
            throw new BusinessRuleException(
                hasPaidPlan ? "interest.daily_limit" : "interest.upgrade_required",
                hasPaidPlan ? $"You reached today's limit of {dailyLimit} sent interests. Try again tomorrow." : $"You reached the free plan's daily limit of {dailyLimit} sent interests. Upgrade your plan to send more.");
        }
    }
}
