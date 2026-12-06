using Matrimony.Subscription.Domain.Entities;
using Matrimony.Subscription.Domain.Enums;
using Matrimony.Subscription.Domain.Values;

namespace Matrimony.Subscription.Domain.Rules;

public static class SubscriptionRules
{
    public const int MaximumReasonLength = 200;

    public static void EnsureCanOpen(SubscriptionPlan plan, SubscriptionOpening opening)
    {
        if (plan.Status != PlanVersionStatus.Published) throw SubscriptionErrors.UnknownPlan();
        if (!plan.IsSelfService) throw SubscriptionErrors.Invalid("price_on_request", $"{plan.Name} is priced on request. Contact the bureau to subscribe.");
        if (plan.Kind == PlanKind.BureauService && (opening.BranchId is null || opening.MatchmakerId is null)) throw SubscriptionErrors.Invalid("bureau_required", "Choose a branch and a matchmaker for the bureau service.");
    }

    public static string ReadReason(string? reason, string fallback) =>
        string.IsNullOrWhiteSpace(reason) ? fallback
        : reason.Trim().Length <= MaximumReasonLength ? reason.Trim()
        : throw SubscriptionErrors.Invalid("invalid_reason", $"The reason can be at most {MaximumReasonLength} characters.");
}
