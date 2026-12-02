using Matrimony.SharedKernel;

namespace Matrimony.MemberOnboarding.Domain.Rules;

public static class OnboardingErrors
{
    public static BusinessRuleException NotFound() => new("onboarding.not_found", "No onboarding case exists for this member. Start onboarding first.");

    public static BusinessRuleException UnknownStep(string code) => new("onboarding.unknown_step", $"Unknown onboarding step '{code}'.");

    public static BusinessRuleException NotOverridable(string code) => new("onboarding.not_overridable", $"The step '{code}' cannot be overridden; it depends on another brick's decision.");

    public static BusinessRuleException ReasonRequired() => new("onboarding.reason_required", "Give a reason; overrides and cancellations are audited.");

    public static BusinessRuleException Closed() => new("onboarding.closed", "This onboarding case is cancelled.");

    public static BusinessRuleException NotReady(IReadOnlyList<string> pendingSteps) =>
        new("onboarding.not_ready", "Complete or override these steps before approval.", pendingSteps);

    public static BusinessRuleException NoProfile() => new("onboarding.no_profile", "The member has not started a profile yet.");
}
