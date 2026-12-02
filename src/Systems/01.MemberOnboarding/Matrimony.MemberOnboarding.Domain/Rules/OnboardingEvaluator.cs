using Matrimony.MemberOnboarding.Domain.Values;

namespace Matrimony.MemberOnboarding.Domain.Rules;

public static class OnboardingEvaluator
{
    public static OnboardingEvaluation Evaluate(OnboardingFacts facts, IReadOnlySet<string> overriddenSteps)
    {
        var steps = OnboardingStepChecks.Evaluate(facts);
        var status = OnboardingStatusRule.Resolve(facts, code => overriddenSteps.Contains(code) || steps.Any(step => step.Code == code && step.IsComplete));
        return new OnboardingEvaluation(steps, status, facts.TenantId, facts.BranchId);
    }

    public static IReadOnlyList<string> ListBlockingSteps(OnboardingEvaluation evaluation, IReadOnlySet<string> overriddenSteps) =>
        evaluation.Steps
            .Where(step => !step.IsComplete && !overriddenSteps.Contains(step.Code) && step.Code is not (OnboardingWorkflow.Approval or OnboardingWorkflow.Publication or OnboardingWorkflow.Subscription))
            .Select(step => OnboardingWorkflow.Require(step.Code).Label)
            .ToList();
}
