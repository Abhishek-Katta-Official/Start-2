using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestReminderRules
{
    public const int MinimumDaysBeforeManualReminder = 2;

    public static void EnsureCanRemind(bool canRemind, InterestPolicySettings settings)
    {
        if (!canRemind) throw new BusinessRuleException("interest.reminder_not_allowed", $"You can send {settings.MaximumRemindersPerRequest} reminder per interest, {MinimumDaysBeforeManualReminder} days after sending it, while it is waiting for a reply.");
    }

    public static void EnsureCanRequestInformation(bool canRequest, InterestPolicySettings settings)
    {
        if (!canRequest) throw new BusinessRuleException("interest.information_request_not_allowed", $"You can ask for more information {settings.MaximumInformationRequests} times per interest.");
    }

    public static bool IsExpiryReminderDue(DateTimeOffset expiresOn, int daysBeforeExpiry, DateTimeOffset now) =>
        daysBeforeExpiry > 0 && expiresOn.AddDays(-daysBeforeExpiry) <= now && expiresOn > now;
}
