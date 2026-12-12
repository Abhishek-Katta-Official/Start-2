using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestPolicyRules
{
    public static InterestPolicySettings EnsureValid(InterestPolicySettings settings)
    {
        var issues = ListIssues(settings);
        return issues.Count == 0 ? settings : throw new BusinessRuleException("interest.invalid_policy", "Some interest policy values are out of range.", issues);
    }

    public static IReadOnlyList<string> ListIssues(InterestPolicySettings settings) =>
        new (bool IsInvalid, string Issue)[]
        {
            (settings.MaximumMessageLength is < 50 or > InterestMessageRules.AbsoluteMaximumLength, $"Message length must be between 50 and {InterestMessageRules.AbsoluteMaximumLength}."),
            (settings.MaximumPendingOutgoing is < 1 or > 500, "Pending outgoing limit must be between 1 and 500."),
            (settings.MaximumPendingIncoming is < 1 or > 5000, "Pending incoming limit must be between 1 and 5000."),
            (settings.FreeDailyRequests is < 0 or > 100, "Free daily limit must be between 0 and 100."),
            (settings.PaidDailyRequests is < 1 or > 100, "Paid daily limit must be between 1 and 100."),
            (settings.ExpirationDays is < 3 or > 90, "Expiry must be between 3 and 90 days."),
            (settings.ReminderDaysBeforeExpiry < 0 || settings.ReminderDaysBeforeExpiry >= settings.ExpirationDays, "The reminder must come before the expiry date."),
            (settings.MaximumRemindersPerRequest is < 0 or > 5, "Reminders per interest must be between 0 and 5."),
            (settings.MaximumInformationRequests is < 0 or > 5, "Information requests per interest must be between 0 and 5."),
            (settings.ReinterestCooldownDays is < 0 or > 365, "Re-interest cooldown must be between 0 and 365 days."),
            (settings.IntroductoryMessageRequired && !settings.AllowIntroductoryMessage, "A message can't be required when messages are turned off."),
            (settings.ReplyNudgeThreshold is < 0 or > InterestReplyNudgeRules.MaximumThreshold, $"The reply nudge threshold must be between 0 (off) and {InterestReplyNudgeRules.MaximumThreshold}."),
            (settings.ReplyNudgeAfterDays is < 1 or > InterestReplyNudgeRules.MaximumAfterDays, $"Days before an interest counts as overdue must be between 1 and {InterestReplyNudgeRules.MaximumAfterDays}."),
        }.Where(check => check.IsInvalid).Select(check => check.Issue).ToList();

    public static InterestPolicySettings Narrow(InterestPolicySettings parent, InterestPolicySettings child) =>
        child with
        {
            AllowSendInterest = child.AllowSendInterest && parent.AllowSendInterest,
            AllowIntroductoryMessage = child.AllowIntroductoryMessage && parent.AllowIntroductoryMessage,
            IntroductoryMessageRequired = (child.IntroductoryMessageRequired || parent.IntroductoryMessageRequired) && child.AllowIntroductoryMessage && parent.AllowIntroductoryMessage,
            MaximumMessageLength = Math.Min(child.MaximumMessageLength, parent.MaximumMessageLength),
            MaximumPendingOutgoing = Math.Min(child.MaximumPendingOutgoing, parent.MaximumPendingOutgoing),
            MaximumPendingIncoming = Math.Min(child.MaximumPendingIncoming, parent.MaximumPendingIncoming),
            FreeDailyRequests = Math.Min(child.FreeDailyRequests, parent.FreeDailyRequests),
            PaidDailyRequests = Math.Min(child.PaidDailyRequests, parent.PaidDailyRequests),
            AllowReminders = child.AllowReminders && parent.AllowReminders,
            MaximumRemindersPerRequest = Math.Min(child.MaximumRemindersPerRequest, parent.MaximumRemindersPerRequest),
            AllowInformationRequest = child.AllowInformationRequest && parent.AllowInformationRequest,
            MaximumInformationRequests = Math.Min(child.MaximumInformationRequests, parent.MaximumInformationRequests),
            AllowReinterestAfterWithdrawal = child.AllowReinterestAfterWithdrawal && parent.AllowReinterestAfterWithdrawal,
            AllowReinterestAfterExpiry = child.AllowReinterestAfterExpiry && parent.AllowReinterestAfterExpiry,
            ReinterestCooldownDays = Math.Max(child.ReinterestCooldownDays, parent.ReinterestCooldownDays),
            AllowReinterestAfterDecline = child.AllowReinterestAfterDecline && parent.AllowReinterestAfterDecline,
            RequireSubscription = child.RequireSubscription || parent.RequireSubscription,
            RequireMatchmakerApproval = child.RequireMatchmakerApproval || parent.RequireMatchmakerApproval,
            AllowBulkInterest = child.AllowBulkInterest && parent.AllowBulkInterest,
            ReplyNudgeThreshold = InterestReplyNudgeRules.NarrowThreshold(parent.ReplyNudgeThreshold, child.ReplyNudgeThreshold),
            ReplyNudgeAfterDays = Math.Min(child.ReplyNudgeAfterDays, parent.ReplyNudgeAfterDays),
        };

    public static void EnsureOnlyTightens(InterestPolicySettings parent, InterestPolicySettings child)
    {
        if (InterestReplyNudgeRules.Loosens(parent, child)) throw new BusinessRuleException("interest.policy_too_loose", "A tenant or branch can only tighten the reply nudge: a lower threshold above zero, or fewer days.", [$"parentThreshold={parent.ReplyNudgeThreshold}", $"parentAfterDays={parent.ReplyNudgeAfterDays}"]);
        if (Narrow(parent, child) != child) throw new BusinessRuleException("interest.policy_weakens_parent", "A tenant or branch policy can only tighten the limits and safety rules set above it.");
    }

    public static EffectiveInterestPolicy Resolve(InterestPolicyLayers layers)
    {
        var platform = layers.Platform?.Settings ?? InterestPolicySettings.Default;
        var tenant = layers.Tenant is null ? platform : Narrow(platform, layers.Tenant.Settings);
        var branch = layers.Branch is null ? tenant : Narrow(tenant, layers.Branch.Settings);
        return new(branch, $"P{layers.Platform?.Version ?? 0}.T{layers.Tenant?.Version ?? 0}.B{layers.Branch?.Version ?? 0}");
    }

    public static InterestPolicySettings ParentFor(InterestPolicyLayers layers, Enums.InterestPolicyScope scope) =>
        scope switch
        {
            Enums.InterestPolicyScope.Branch => Resolve(layers with { Branch = null }).Settings,
            Enums.InterestPolicyScope.Tenant => Resolve(layers with { Tenant = null, Branch = null }).Settings,
            _ => InterestPolicySettings.Default with { AllowReinterestAfterDecline = true, AllowBulkInterest = true, MaximumMessageLength = InterestMessageRules.AbsoluteMaximumLength, MaximumPendingOutgoing = 500, MaximumPendingIncoming = 5000, FreeDailyRequests = 100, PaidDailyRequests = 100, MaximumRemindersPerRequest = 5, MaximumInformationRequests = 5, ReinterestCooldownDays = 0, ReplyNudgeThreshold = 0, ReplyNudgeAfterDays = InterestReplyNudgeRules.MaximumAfterDays },
        };
}
